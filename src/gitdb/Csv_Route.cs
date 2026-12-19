using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using Dapper;

namespace GitDB
{
    class Csv_Route : ICsvEntity
    {
        class State
        {
            public Callsign Callsign { get; set; }

            public string AirlineCode { get; set; }

            public string AirportCodes { get; set; }
        }

        class RawData
        {
            public int RouteId { get; set; }

            public string Callsign { get; set; }

            public string AirlineIcao { get; set; }

            public string AirlineIata { get; set; }

            public string AirlineCode => Csv_Airline.AirlineCode(AirlineIcao, AirlineIata);

            public string AirportIcao { get; set; }

            public string AirportIata { get; set; }

            public string AirportCode => Csv_Airport.AirportCode(AirportIcao, AirportIata);
        }

        private List<State> _State = new List<State>();

        /// <inheritdoc/>
        public void LoadCurrentState(IDbConnection connection)
        {
            var recordQuery = connection.Query<RawData>(@"
                WITH [visit] AS (
                    SELECT [RouteId]
                          ,0 AS [Part]
                          ,0 AS [SequenceNo]
                          ,[FromAirportId] AS [AirportId]
                    FROM   [Route]

                    UNION ALL

                    SELECT [RouteId]
                          ,1
                          ,[SequenceNo]
                          ,[AirportId]
                    FROM   [RouteStop]

                    UNION ALL

                    SELECT [RouteId]
                          ,2
                          ,0
                          ,[ToAirportId]
                    FROM   [Route]
                )
                SELECT   [route].[RouteId]
                        ,[route].[Callsign]
                        ,[airline].[Icao] AS [AirlineIcao]
                        ,[airline].[Iata] AS [AirlineIata]
                        ,[airport].[Icao] AS [AirportIcao]
                        ,[airport].[Iata] AS [AirportIata]
                FROM     [Route]   AS [route]
                JOIN     [visit]                ON [route].[RouteId] = [visit].[RouteId]
                JOIN     [Airline] AS [airline] ON [route].[AirlineId] = [airline].[AirlineId]
                JOIN     [Airport] AS [airport] ON [visit].[AirportId] = [airport].[AirportId]
                ORDER BY [route].[RouteId]
                        ,[visit].[Part]
                        ,[visit].[SequenceNo]
            ");

            var currentRouteID = -1;
            State currentState = null;

            _State.Clear();

            foreach(var rawData in recordQuery) {
                if(currentRouteID != rawData.RouteId) {
                    currentRouteID = rawData.RouteId;
                    var callsign = new Callsign(rawData.Callsign);

                    if(!callsign.IsOriginalCallsignValid) {
                        CommandRunner.ReportProgress($"  * Bad callsign detected, ignoring route: {rawData.Callsign}");
                        currentState = null;
                    } else {
                        currentState = new State() {
                            Callsign =      callsign,
                            AirlineCode =   rawData.AirlineCode,
                        };
                        _State.Add(currentState);
                    }
                }
                if(currentState != null) {
                    var builder = new StringBuilder(currentState.AirportCodes ?? "");
                    if(builder.Length > 0) {
                        builder.Append('-');
                    }
                    builder.Append(rawData.AirportCode);
                    currentState.AirportCodes = String.Intern(builder.ToString());
                }
            }
        }

        /// <inheritdoc/>
        public VirtualFileSystem WriteStateToVirtualFileSystem()
        {
            var result = new VirtualFileSystem() {
                DeleteAllMissingFilesUnder =               GitDirectoryStructure.RouteFolder,
                DeleteAllEmptyFolders =                    true,
                IgnoreExtensionsWhenDeletingMissingFiles = { ".md", },
            };

            var countsByCode = _State
                .GroupBy(r => r.Callsign.Code)
                .ToDictionary(r => r.Key, r => r.Count());

            var groupedRoutes = _State
                .GroupBy(r => RouteFileName(r, countsByCode), r => r);

            foreach(var kvp in groupedRoutes) {
                var fileName = Path.Combine(
                    GitDirectoryStructure.RouteFolder,
                    kvp.Key.Substring(0, 1),
                    kvp.Key
                );
                var csvWriter = new CsvWriter();
                var codeDuplicateFilter = new DuplicateFilter();
                var content = csvWriter.GenerateLines(
                    kvp.OrderBy(r => r.Callsign.TrimmedCallsign ?? ""),
                    new string[] {
                        "Callsign",
                        "Code",
                        "Number",
                        "AirlineCode",
                        "AirportCodes",
                    },
                    (route, csv) => new string[] {
                        csv.Format(route.Callsign.TrimmedCallsign),
                        csv.Format(route.Callsign.Code),
                        csv.Format(route.Callsign.TrimmedNumber),
                        csv.Format(route.AirlineCode),
                        csv.Format(route.AirportCodes),
                    },
                    filterRecords: (route) => codeDuplicateFilter.IsFirstInstance(route.Callsign.TrimmedCallsign)
                );
                result.TextFileContentByRelativePath[fileName] = content;
            }

            return result;
        }

        private string RouteFileName(State record, Dictionary<string, int> countsByCode)
        {
            var count = countsByCode[record.Callsign.Code];
            var trimmedNumber = record.Callsign.TrimmedNumber;

            var suffix = "-all";
            if(count > 10000) {
                suffix = trimmedNumber.Length == 0
                    ? "-"
                    : $"-{trimmedNumber[0]}";
            }

            return FileSystemHelper.FileNameFromFirstLettersOf(
                record.Callsign.Code,
                length: record.Callsign.Code.Length,
                suffix: suffix  // Prevent use of restricted filenames like CON and NUL, break up very large sets
            );
        }
    }
}
