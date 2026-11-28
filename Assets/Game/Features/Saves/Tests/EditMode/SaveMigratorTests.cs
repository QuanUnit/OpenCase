using System;
using System.Collections.Generic;
using Features.Saves.Migrations;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Features.Saves.Tests.EditMode
{
    public class SaveMigratorTests
    {
        [Test]
        public void Migrate_SameVersion_DoesNothing()
        {
            var migrator = new SaveMigrator(new List<ISaveMigration>());
            var save = new JObject { ["Version"] = 1 };

            migrator.Migrate(save, 1);

            Assert.AreEqual(1, save["Version"].Value<int>());
        }

        [Test]
        public void Migrate_TwoSteps_AppliesInOrderAndSetsVersion()
        {
            var migrations = new List<ISaveMigration>
            {
                new FakeMigration(2, save => ((JArray)save["Steps"]).Add(2)),
                new FakeMigration(1, save => ((JArray)save["Steps"]).Add(1))
            };
            var migrator = new SaveMigrator(migrations);
            var save = new JObject { ["Version"] = 1, ["Steps"] = new JArray() };

            migrator.Migrate(save, 3);

            CollectionAssert.AreEqual(new[] { 1, 2 }, save["Steps"].ToObject<int[]>());
            Assert.AreEqual(3, save["Version"].Value<int>());
        }

        [Test]
        public void Migrate_MissingStep_Throws()
        {
            var migrations = new List<ISaveMigration>
            {
                new FakeMigration(2, save => { })
            };
            var migrator = new SaveMigrator(migrations);
            var save = new JObject { ["Version"] = 1 };

            Assert.Throws<InvalidOperationException>(() => migrator.Migrate(save, 3));
        }

        [Test]
        public void Migrate_NewerThanTarget_Throws()
        {
            var migrator = new SaveMigrator(new List<ISaveMigration>());
            var save = new JObject { ["Version"] = 5 };

            Assert.Throws<InvalidOperationException>(() => migrator.Migrate(save, 3));
        }
    }
}
