using System.Data;
using System.IO;
using System.Linq;
using Dapper;

namespace GitDB
{
    class Csv_Aircraft : ICsvEntity
    {
        class State
        {
            public string Icao { get; set; }

            public string Registration { get; set; }

            public string ModelIcao { get; set; }

            public string Manufacturer { get; set; }

            public string Model { get; set; }

            public string ModelWithManufacturer { get; set; }

            public string ModelWithoutManufacturer { get; set; }

            public bool IsPrivateOperator { get; set; }

            public string Operator { get; set; }

            public string AirlineIcao { get; set; }

            public string AirlineIata { get; set; }

            public string AirlineCode => Csv_Airline.AirlineCode(AirlineIcao, AirlineIata);

            public string SerialNumber { get; set; }

            public int? YearBuilt { get; set; }
        }

        private State[] _State = new State[0];

        /// <inheritdoc/>
        public void LoadCurrentState(IDbConnection connection)
        {
            _State = connection.Query<State>(@"
                SELECT    [aircraft].[Icao]
                         ,[aircraft].[Registration]
                         ,[modelType].[Icao] AS [ModelIcao]
                         ,[aircraft].[Manufacturer]
                         ,[aircraft].[Model]
                         ,[aircraft].[IsPrivateOperator]
                         ,[aircraft].[Operator]
                         ,[airline].[Icao] AS [AirlineIcao]
                         ,[airline].[Iata] AS [AirlineIata]
                         ,[aircraft].[SerialNumber]
                         ,[aircraft].[YearBuilt]
                FROM      [Aircraft]  AS [aircraft]
                JOIN      [ModelType] AS [modelType] ON [aircraft].[ModelTypeId] = [modelType].[ModelTypeId]
                LEFT JOIN [Airline]   AS [airline]   ON [aircraft].[AirlineId] = [airline].[AirlineId]
                ORDER BY  [aircraft].[AircraftId]
            ")
            .ToArray();

            foreach(var state in _State) {
                ModelAndManufacturerSplitter.SplitManufacturerAndModel(
                    state.Manufacturer,
                    state.Model,
                    out var withManufacturer,
                    out var withoutManufacturer
                );
                state.ModelWithManufacturer = withManufacturer;
                state.ModelWithoutManufacturer = withoutManufacturer;
            }
        }

        /// <inheritdoc/>
        public VirtualFileSystem WriteStateToVirtualFileSystem()
        {
            var result = new VirtualFileSystem() {
                DeleteAllMissingFilesUnder =               GitDirectoryStructure.AircraftFolder,
                DeleteAllEmptyFolders =                    true,
                IgnoreExtensionsWhenDeletingMissingFiles = { ".md", },
            };

            var groupedAircraft = _State
                .GroupBy(r => AircraftFileName(r), r => r);

            foreach(var kvp in groupedAircraft) {
                var fileName = Path.Combine(
                    GitDirectoryStructure.AircraftFolder,
                    kvp.Key.Substring(0, 1),
                    kvp.Key.Substring(0, 2),
                    kvp.Key
                );
                var csvWriter = new CsvWriter();
                var codeDuplicateFilter = new DuplicateFilter();
                var content = csvWriter.GenerateLines(
                    kvp.OrderBy(r => r.Icao),
                    new string[] {
                        "ICAO",
                        "Registration",
                        "ModelICAO",
                        "Manufacturer",
                        "Model",
                        "ManufacturerAndModel",
                        "IsPrivateOperator",
                        "Operator",
                        "AirlineCode",
                        "SerialNumber",
                        "YearBuilt",
                    },
                    (aircraft, csv) => new string[] {
                        csv.Format(aircraft.Icao),
                        csv.Format(aircraft.Registration),
                        csv.Format(aircraft.ModelIcao),
                        csv.Format(aircraft.Manufacturer),
                        csv.Format(aircraft.ModelWithoutManufacturer),
                        csv.Format(aircraft.ModelWithManufacturer),
                        csv.Format(aircraft.IsPrivateOperator),
                        csv.Format(aircraft.Operator),
                        csv.Format(aircraft.AirlineCode),
                        csv.Format(aircraft.SerialNumber),
                        csv.Format(aircraft.YearBuilt),
                    },
                    filterRecords: (aircraft) => codeDuplicateFilter.IsFirstInstance(aircraft.Icao)
                );
                result.TextFileContentByRelativePath[fileName] = content;
            }

            return result;
        }

        private string AircraftFileName(State record) => FileSystemHelper.FileNameFromFirstLettersOf(record.Icao, length: 3);
    }
}
