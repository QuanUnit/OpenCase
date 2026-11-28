using Newtonsoft.Json.Linq;

namespace Features.Saves.Migrations
{
    public interface ISaveMigration
    {
        public int FromVersion { get; }

        public void Apply(JObject save);
    }
}
