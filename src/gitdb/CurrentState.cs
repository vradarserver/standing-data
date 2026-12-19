using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace GitDB
{
    class CurrentState
    {
        private readonly ICsvEntity[] _CsvEntities;

        public CurrentState(bool includeCredits)
        {
            var entities = new List<ICsvEntity>() {
                new Csv_Aircraft(),
                new Csv_Airline(),
                new Csv_Airport(),
                new Csv_CodeBlock(),
                new Csv_Country(),
                new Csv_ModelType(),
                new Csv_Route(),
            };

            if(includeCredits) {
                entities.AddRange(new ICsvEntity[] {
                    new Csv_Credits(Csv_Credits.Entity.Aircraft),
                    new Csv_Credits(Csv_Credits.Entity.Airlines),
                    new Csv_Credits(Csv_Credits.Entity.Airports),
                    new Csv_Credits(Csv_Credits.Entity.Routes),
                });
            }

            _CsvEntities = entities.ToArray();
        }

        public void LoadCurrentState(IDbConnection connection)
        {
            foreach(var entity in _CsvEntities) {
                entity.LoadCurrentState(connection);
            }
        }

        public IList<VirtualFileSystem> GetVirtualFileSystems()
        {
            return _CsvEntities
                .Select(r => r.WriteStateToVirtualFileSystem())
                .ToArray();
        }
    }
}
