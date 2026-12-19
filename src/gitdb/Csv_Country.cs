using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Dapper;

namespace GitDB
{
    class Csv_Country : ICsvEntity
    {
        class State
        {
            public string Iso2 { get; set; }

            public string Name { get; set; }
        }

        private IList<State> _State = new State[0];

        /// <inheritdoc/>
        public void LoadCurrentState(IDbConnection connection)
        {
            _State = connection.Query<State>(@"
                SELECT   [Iso2]
                        ,[Name]
                FROM     [Country]
                ORDER BY [CountryId]
            ")
            .ToArray();
        }

        /// <inheritdoc/>
        public VirtualFileSystem WriteStateToVirtualFileSystem()
        {
            var csvWriter = new CsvWriter();
            var content = csvWriter.GenerateLines(
                _State.OrderBy(r => r.Iso2),
                columnNames: new string[] {
                    "ISO",
                    "Name",
                },
                formatValues: (row, csv) => new string[] {
                    csv.Format(row.Iso2),
                    csv.Format(row.Name),
                }
            );

            var result = new VirtualFileSystem();
            var fileName = Path.Combine(GitDirectoryStructure.CountryFolder, "countries.csv");
            result.TextFileContentByRelativePath[fileName] = content;

            return result;
        }
    }
}
