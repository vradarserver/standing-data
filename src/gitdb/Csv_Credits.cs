using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using Dapper;

namespace GitDB
{
    class Csv_Credits : ICsvEntity
    {
        class State
        {
            public string Name { get; set; }

            public int Contributions { get; set; }
        }

        public enum Entity
        {
            Aircraft,

            Airlines,

            Airports,

            Routes,
        }

        private readonly Entity _Entity;

        private IList<State> _State = new State[0];

        public Csv_Credits(Entity entity)
        {
            _Entity = entity;
        }

        /// <inheritdoc/>
        public void LoadCurrentState(IDbConnection connection)
        {
            string entityType;
            switch(_Entity) {
                case Entity.Aircraft:   entityType = "Aircraft"; break;
                case Entity.Airlines:   entityType = "Airline"; break;
                case Entity.Airports:   entityType = "Airport"; break;
                case Entity.Routes:     entityType = "Route"; break;
                default:                throw new NotImplementedException();
            }

            _State = connection.Query<State>(@"
                SELECT   [Name]
                        ,[Contributions]
                FROM     [Credit]
                WHERE    [EntityType] = @entityType
                ORDER BY [CreditId]
            ", new { entityType })
            .ToArray();

            foreach(var state in _State) {
                state.Name = state.Name
                    .Replace("|", "")
                    .Replace("`", "");
            }
        }

        /// <inheritdoc/>
        public VirtualFileSystem WriteStateToVirtualFileSystem()
        {
            var result = new VirtualFileSystem();

            string folder;
            switch(_Entity) {
                case Entity.Aircraft:   folder = GitDirectoryStructure.AircraftFolder; break;
                case Entity.Airlines:   folder = GitDirectoryStructure.AirlineFolder; break;
                case Entity.Airports:   folder = GitDirectoryStructure.AirportFolder; break;
                case Entity.Routes:     folder = GitDirectoryStructure.RouteFolder; break;
                default:                throw new NotImplementedException();
            }
            var fileName = Path.Combine(folder, "CREDITS.md");

            var buffer = new StringBuilder();
            buffer.AppendLine($@"# Credits

These are all of the users that have submitted {_Entity.ToString().ToLower()} to the database.

Please note that credit files are updated less frequently than the data files.
");

            var longestName = Math.Max(
                "Name".Length,
                _State
                    .Select(r => r.Name.Length + 2)
                    .DefaultIfEmpty()
                    .Max()
            );
            string paddedName(string n) => $"{n}{new String(' ', longestName - (n ?? "").Length)}";
            string quotedPaddedName(string n) => paddedName($"`{n}`");

            buffer.AppendLine($"| {paddedName("Name")} | Contributions |");
            buffer.AppendLine($"| {paddedName(":--")} | --: |");

            foreach(var state in _State) {
                buffer.AppendLine($"| {quotedPaddedName(state.Name)} | {state.Contributions:N0} |");
            }
            result.TextFileContentByRelativePath[fileName] = VirtualFileSystem.ConvertTextToLines(buffer.ToString());

            return result;
        }
    }
}
