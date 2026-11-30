using Features.Cases.Configs;
using Features.Cases.Services;
using Features.Skins.Data;
using Features.Skins.Services;
using QCore.Tools.Collections;
using Shared.Tools.Random;

namespace Features.OthersDrop.Services
{
    public class OthersDropGenerator : IOthersDropGenerator
    {
        private readonly ICasesDatabaseService _casesDatabaseService;
        private readonly ISkinFactory _skinFactory;
        private readonly IRandomSource _random;

        private WeightedMap<CaseConfig> _cases;

        public OthersDropGenerator(ICasesDatabaseService casesDatabaseService, ISkinFactory skinFactory, IRandomSource random)
        {
            _casesDatabaseService = casesDatabaseService;
            _skinFactory = skinFactory;
            _random = random;
        }

        public Skin Next()
        {
            if (_cases == null)
            {
                _cases = CreateCasesMap();
            }

            var caseConfig = _cases.GetRandom(_random);
            var skinConfig = caseConfig.SkinsMapEntries.GetRandom(_random);

            return _skinFactory.CreateRandom(skinConfig);
        }

        private WeightedMap<CaseConfig> CreateCasesMap()
        {
            var cases = new WeightedMap<CaseConfig>();

            foreach (var category in _casesDatabaseService.AllCases)
            {
                foreach (var caseConfig in category.Value)
                {
                    if (caseConfig.Price <= 0f)
                    {
                        continue;
                    }

                    cases.Add(caseConfig, 1f / caseConfig.Price);
                }
            }

            return cases;
        }
    }
}
