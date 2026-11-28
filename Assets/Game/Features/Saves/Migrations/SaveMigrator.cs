using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Features.Saves.Migrations
{
    public class SaveMigrator
    {
        private readonly Dictionary<int, ISaveMigration> _migrations = new Dictionary<int, ISaveMigration>();

        public SaveMigrator(List<ISaveMigration> migrations)
        {
            foreach (var migration in migrations)
            {
                _migrations.Add(migration.FromVersion, migration);
            }
        }

        public void Migrate(JObject save, int targetVersion)
        {
            var version = save[SaveFormat.VersionField].Value<int>();

            if (version > targetVersion)
            {
                throw new InvalidOperationException($"Save version {version} is newer than target {targetVersion}");
            }

            while (version < targetVersion)
            {
                if (_migrations.TryGetValue(version, out var migration) == false)
                {
                    throw new InvalidOperationException($"No migration from save version {version}");
                }

                migration.Apply(save);
                version++;
                save[SaveFormat.VersionField] = version;
            }
        }
    }
}
