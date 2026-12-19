using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Dapper;

namespace GitDB
{
    class Csv_CodeBlock : ICsvEntity
    {
        class State
        {
            public string Start { get; set; }

            public string Finish { get; set; }

            public int Count { get; set; }

            public string Bitmask { get; set; }

            public string SignificantBitmask { get; set; }

            public bool IsMilitary { get; set; }

            public string CountryISO2 { get; set; }
        }

        private IList<State> _State = new State[0];

        /// <inheritdoc/>
        public void LoadCurrentState(IDbConnection connection)
        {
            _State = connection.Query<State>(@"
                WITH [extendedBlock] AS (
                    SELECT [CodeBlockId]
                          ,[CountryId]
                          ,[BitMask]
                          ,[SignificantBitMask]
                          ,[IsMilitary]
                          ,((~[SignificantBitMask]) | [BitMask]) & 0xFFFFFF AS [LastCode]
                    FROM   [CodeBlock]
                )
                SELECT   printf('%06X', [block].[BitMask]) AS [Start]
                        ,printf('%06X', [block].[LastCode]) AS [Finish]
                        ,[block].[LastCode] - [block].[BitMask] + 1 AS [Count]
                        ,printf('%06X', [block].[BitMask]) AS [Bitmask]
                        ,printf('%06X', [block].[SignificantBitMask]) AS [SignificantBitmask]
                        ,[block].[IsMilitary]
                        ,[country].[Iso2] AS [CountryISO2]
                FROM     [extendedBlock] AS [block]
                JOIN     [Country]       AS [country] ON [block].[CountryId] = [country].[CountryId]
                ORDER BY [block].[BitMask]
                        ,[Count] DESC
                        ,[block].[CodeBlockId]
            ")
            .ToArray();
        }

        /// <inheritdoc/>
        public VirtualFileSystem WriteStateToVirtualFileSystem()
        {
            var result = new VirtualFileSystem();

            var csvWriter = new CsvWriter();
            var fileName = Path.Combine(GitDirectoryStructure.CodeBlocksFolder, "code-blocks.csv");
            var fullContent = csvWriter.GenerateLines(
                    _State,
                    new string[] {
                        "Start",
                        "Finish",
                        "Count",
                        "Bitmask",
                        "SignificantBitmask",
                        "IsMilitary",
                        "CountryISO2",
                    },
                    (block, csv) => new string[] {
                        csv.Format(block.Start),
                        csv.Format(block.Finish),
                        csv.Format(block.Count),
                        csv.Format(block.Bitmask),
                        csv.Format(block.SignificantBitmask),
                        csv.Format(block.IsMilitary),
                        csv.Format(block.CountryISO2),
                    }
                );
            result.TextFileContentByRelativePath[fileName] = fullContent;

            return result;
        }
    }
}
