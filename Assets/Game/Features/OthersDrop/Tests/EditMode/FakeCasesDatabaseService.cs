using System.Collections.Generic;
using Features.Cases.Configs;
using Features.Cases.Data;
using Features.Cases.Services;
using QCore.Tools.Collections;

namespace Features.OthersDrop.Tests.EditMode
{
    public class FakeCasesDatabaseService : ICasesDatabaseService
    {
        public int AllCasesReadsCount { get; private set; }

        public IReadOnlyList<KeyValue<CasesCategory, List<CaseConfig>>> AllCases
        {
            get
            {
                AllCasesReadsCount++;

                return _categories;
            }
        }

        private readonly List<KeyValue<CasesCategory, List<CaseConfig>>> _categories = new List<KeyValue<CasesCategory, List<CaseConfig>>>();

        public void AddCategory(params CaseConfig[] cases)
        {
            _categories.Add(new KeyValue<CasesCategory, List<CaseConfig>>(new CasesCategory(), new List<CaseConfig>(cases)));
        }

        public CaseConfig GetCaseById(CaseId id)
        {
            foreach (var category in _categories)
            {
                foreach (var caseConfig in category.Value)
                {
                    if (caseConfig.Id == id)
                    {
                        return caseConfig;
                    }
                }
            }

            return null;
        }

        public bool TryGetCaseById(CaseId id, out CaseConfig caseConfig)
        {
            caseConfig = GetCaseById(id);

            return caseConfig != null;
        }

        public CaseConfig GetClosestByPrice(float price)
        {
            return null;
        }
    }
}
