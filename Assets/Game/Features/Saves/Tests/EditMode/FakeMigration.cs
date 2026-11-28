using System;
using Features.Saves.Migrations;
using Newtonsoft.Json.Linq;

namespace Features.Saves.Tests.EditMode
{
    public class FakeMigration : ISaveMigration
    {
        private readonly Action<JObject> _apply;

        public FakeMigration(int fromVersion, Action<JObject> apply)
        {
            FromVersion = fromVersion;
            _apply = apply;
        }

        public int FromVersion { get; }

        public void Apply(JObject save)
        {
            _apply(save);
        }
    }
}
