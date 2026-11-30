using System.Collections.Generic;
using Features.Cases.Configs;
using Features.Cases.Data;
using Features.Cases.Services;
using QCore.Tools.Collections;

namespace Features.Cases.Tests.EditMode
{
    public class FakeCasesDatabaseService : ICasesDatabaseService
    {
        public IReadOnlyList<KeyValue<CasesCategory, List<CaseConfig>>> AllCases => null;

        private readonly List<CaseConfig> _cases = new List<CaseConfig>();

        public void Add(CaseConfig config)
        {
            _cases.Add(config);
        }

        public CaseConfig GetCaseById(CaseId id)
        {
            return _cases.Find(config => config.Id == id);
        }
    }
}
