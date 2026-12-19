using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Dapper;

namespace GitDB
{
    class Csv_ModelType : ICsvEntity
    {
        class State
        {
            public string Icao { get; set; }

            public string Manufacturer { get; set; }

            public string Model { get; set; }

            public string Engines { get; set; }

            public string EngineTypeCode { get; set; }

            public string EnginePlacementCode { get; set; }

            public string SpeciesCode { get; set; }

            public string WakeTurbulenceCode { get; set; }

            public bool IsActive { get; set; }

            public DateTime TypeCreated { get; set; }   // Only used for sorting, not shown
        }

        private IList<State> _State = new State[0];

        /// <inheritdoc/>
        public void LoadCurrentState(IDbConnection connection)
        {
            _State = connection.Query<State>(@"
                SELECT   [Icao]
                        ,[Manufacturer]
                        ,[Model]
                        ,[Engines]
                        ,[EngineTypeCode]
                        ,[EnginePlacementCode]
                        ,[SpeciesCode]
                        ,[WakeTurbulenceCode]
                        ,[TypeCreated]
                        ,[IsActive]
                FROM     [ModelType]
                ORDER BY [ModelTypeId]
            ")
            .ToArray();
        }

        /// <inheritdoc/>
        public VirtualFileSystem WriteStateToVirtualFileSystem()
        {
            var result = new VirtualFileSystem() {
                DeleteAllMissingFilesUnder =               GitDirectoryStructure.ModelTypeFolder,
                DeleteAllEmptyFolders =                    true,
                IgnoreExtensionsWhenDeletingMissingFiles = { ".md", },
            };

            var groupedIcaos = _State
                .GroupBy(r => ModelTypeFileName(r), r => r);

            foreach(var kvp in groupedIcaos.OrderBy(r => r.Key)) {
                var fileName = Path.Combine(
                    GitDirectoryStructure.ModelTypeFolder,
                    kvp.Key
                );
                var csvWriter = new CsvWriter();
                var content = csvWriter.GenerateLines(
                    kvp.OrderBy(r => r.Icao ?? "")
                       .ThenBy(r => r.IsActive ? 0 : 1)
                       .ThenBy(r => r.Manufacturer, StringComparer.InvariantCultureIgnoreCase)
                       .ThenBy(r => r.Model, StringComparer.InvariantCultureIgnoreCase)
                       .ThenBy(r => r.TypeCreated),
                    new string[] {
                        "ICAO",
                        "Manufacturer",
                        "Model",
                        "Engines",
                        "EngineTypeCode",
                        "EnginePlacementCode",
                        "SpeciesCode",
                        "WakeTurbulenceCode",
                        "IsActive",
                    },
                    (model, csv) => new string[] {
                        csv.Format(model.Icao),
                        csv.Format(model.Manufacturer),
                        csv.Format(model.Model),
                        csv.Format(model.Engines),
                        csv.Format(model.EngineTypeCode),
                        csv.Format(model.EnginePlacementCode),
                        csv.Format(model.SpeciesCode),
                        csv.Format(model.WakeTurbulenceCode),
                        csv.Format(model.IsActive),
                    }
                );
                result.TextFileContentByRelativePath[fileName] = content;
            }

            return result;
        }

        private string ModelTypeFileName(State record) => FileSystemHelper.FileNameFromFirstLettersOf(record.Icao, length: 1);
    }
}
