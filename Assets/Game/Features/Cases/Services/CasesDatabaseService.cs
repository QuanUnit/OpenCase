using System;
using System.Collections.Generic;
using System.Linq;
using QCore.Tools.Collections;
using Features.Cases.Configs;
using Features.Cases.Data;
using Shared.Lifecycle;

namespace Features.Cases.Services
{
    public class CasesDatabaseService : ICasesDatabaseService, IInitializableService
    {
        private readonly AllCasesConfig _allCasesConfig;

        public IReadOnlyList<KeyValue<CasesCategory, List<CaseConfig>>> AllCases => _sortedCategories;
        private Dictionary<CaseId, CaseConfig> _allCasesMap;
        private List<KeyValue<CasesCategory, List<CaseConfig>>> _sortedCategories;

        public CasesDatabaseService(AllCasesConfig allCasesConfig)
        {
            _allCasesConfig = allCasesConfig;
        }

        public void Init()
        {
            _allCasesMap = _allCasesConfig.CategoriesMap.SelectMany(a => a.Value)
                .ToDictionary(a => a.Id, b => b);

            _sortedCategories = _allCasesConfig.CategoriesMap
                .Select(pair => new KeyValue<CasesCategory, List<CaseConfig>>(pair.Key, pair.Value.OrderBy(caseConfig => caseConfig.Price).ToList()))
                .ToList();
        }
        
        public CaseConfig GetCaseById(CaseId id)
        {
            return _allCasesMap[id];
        }

        public bool TryGetCaseById(CaseId id, out CaseConfig caseConfig)
        {
            return _allCasesMap.TryGetValue(id, out caseConfig);
        }

        public CaseConfig GetClosestByPrice(float price)
        {
            return _allCasesMap.Values
                .Where(caseConfig => caseConfig.Price > 0f)
                .OrderBy(caseConfig => Math.Abs(Math.Log(caseConfig.Price / price)))
                .First();
        }
    }
}