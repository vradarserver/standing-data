using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Dapper;

namespace GitDB
{
    class Csv_Airline : ICsvEntity
    {
        class State
        {
            public string Code => AirlineCode(Icao, Iata);

            public string Name { get; set; }

            public string Icao { get; set; }

            public string Iata { get; set; }

            public string PositioningFlightPattern { get; set; }

            public string CharterFlightPattern { get; set; }
        }

        private IList<State> _State = new State[0];

        /// <inheritdoc/>
        public void LoadCurrentState(IDbConnection connection)
        {
            _State = connection.Query<State>(@"
                SELECT   [Name]
                        ,[Icao]
                        ,[Iata]
                        ,[PositioningFlightPattern]
                        ,[CharterFlightPattern]
                FROM     [Airline]
                WHERE    [IsActive] = 1
                ORDER BY [AirlineId]
            ")
            .ToArray();
        }

        /// <inheritdoc/>
        public VirtualFileSystem WriteStateToVirtualFileSystem()
        {
            var result = new VirtualFileSystem();

            var csvWriter = new CsvWriter();
            var fileName = Path.Combine(GitDirectoryStructure.AirlineFolder, "airlines.csv");
            var fullDuplicateFilter = new DuplicateFilter();
            var fullContent = csvWriter.GenerateLines(
                    _State.OrderBy(r => r.Code ?? ""),
                    new string[] {
                        "Code",
                        "Name",
                        "ICAO",
                        "IATA",
                        "PositioningFlightPattern",
                        "CharterFlightPattern",
                    },
                    (airline, csv) => new string[] {
                        csv.Format(airline.Code),
                        csv.Format(airline.Name),
                        csv.Format(airline.Icao),
                        csv.Format(airline.Iata),
                        csv.Format(airline.PositioningFlightPattern),
                        csv.Format(airline.CharterFlightPattern)
                    },
                    filterRecords: (airline) => fullDuplicateFilter.IsFirstInstance(airline.Code)
                );
            result.TextFileContentByRelativePath[fileName] = fullContent;

            return result;
        }

        public static string AirlineCode(string icao, string iata) => String.IsNullOrEmpty(icao) ? iata : icao;
    }
}
