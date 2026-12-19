using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Dapper;

namespace GitDB
{
    class Csv_Airport : ICsvEntity
    {
        class State
        {
            public string Code => AirportCode(Icao, Iata);

            public string Name { get; set; }

            public string Icao { get; set; }

            public string Iata { get; set; }

            public string Location { get; set; }

            public string CountryIso2 { get; set; }

            public double Latitude { get; set; }

            public double Longitude { get; set; }

            public int AltitudeFeet { get; set; }
        }

        private IList<State> _State = new State[0];

        /// <inheritdoc/>
        public void LoadCurrentState(IDbConnection connection)
        {
            _State = connection.Query<State>(@"
                SELECT   [airport].[Name]
                        ,[airport].[Icao]
                        ,[airport].[Iata]
                        ,[airport].[Location]
                        ,[country].[Iso2] AS [CountryIso2]
                        ,[airport].[Latitude]
                        ,[airport].[Longitude]
                        ,[airport].[AltitudeFeet]
                FROM     [Airport] AS [airport]
                JOIN     [Country] AS [country] ON [airport].[CountryId] = [country].[CountryId]
                ORDER BY [airport].[AirportId]
            ")
            .ToArray();
        }

        /// <inheritdoc/>
        public VirtualFileSystem WriteStateToVirtualFileSystem()
        {
            var result = new VirtualFileSystem() {
                DeleteAllMissingFilesUnder =               GitDirectoryStructure.AirportFolder,
                DeleteAllEmptyFolders =                    true,
                IgnoreExtensionsWhenDeletingMissingFiles = { ".md", },
            };

            var groupedAirports = _State
                .GroupBy(r => AirportFileName(r), r => r);

            foreach(var kvp in groupedAirports) {
                var fileName = Path.Combine(
                    GitDirectoryStructure.AirportFolder,
                    kvp.Key.Substring(0, 1),
                    kvp.Key
                );
                var csvWriter = new CsvWriter();
                var codeDuplicateFilter = new DuplicateFilter();
                var content = csvWriter.GenerateLines(
                    kvp.OrderBy(r => r.Code ?? ""),
                    new string[] {
                        "Code",
                        "Name",
                        "ICAO",
                        "IATA",
                        "Location",
                        "CountryISO2",
                        "Latitude",
                        "Longitude",
                        "AltitudeFeet",
                    },
                    (airport, csv) => new string[] {
                        csv.Format(airport.Code),
                        csv.Format(airport.Name),
                        csv.Format(airport.Icao),
                        csv.Format(airport.Iata),
                        csv.Format(airport.Location),
                        csv.Format(airport.CountryIso2),
                        csv.Format(airport.Latitude, 6),
                        csv.Format(airport.Longitude, 6),
                        csv.Format(airport.AltitudeFeet),
                    },
                    filterRecords: (airport) => codeDuplicateFilter.IsFirstInstance(airport.Code)
                );
                result.TextFileContentByRelativePath[fileName] = content;
            }

            return result;
        }

        public static string AirportCode(string icao, string iata) => String.IsNullOrEmpty(icao) ? iata : icao;

        private string AirportFileName(State record) => FileSystemHelper.FileNameFromFirstLettersOf(record.Code, length: 2);
    }
}
