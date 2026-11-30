using Features.Cases.Configs;
using Features.Skins.Configs;
using Features.Skins.Services;
using Shared.Economy;
using Shared.Tools.Random;

namespace Features.RemoteConfigs.Editor.Cases
{
    public class CaseMonteCarloSimulator
    {
        private readonly IRandomSource _random;
        private readonly SkinFactory _skinFactory;

        public CaseMonteCarloSimulator(SkinsGlobalSettingsConfig globalSettingsConfig)
        {
            _random = new UnityRandomSource();
            _skinFactory = new SkinFactory(globalSettingsConfig, _random);
        }

        public CaseSimulationResult Run(CaseConfig caseConfig, int opensCount)
        {
            var totalValue = 0d;
            var profitableCount = 0;

            for (var index = 0; index < opensCount; index++)
            {
                var skinConfig = caseConfig.SkinsMapEntries.GetRandom(_random);
                var skin = _skinFactory.CreateRandom(skinConfig);

                totalValue += skin.Price.ToUnits();

                if (skin.Price >= MoneyMath.FromUnits(caseConfig.Price))
                {
                    profitableCount++;
                }
            }

            return new CaseSimulationResult(opensCount, totalValue / opensCount, (double)profitableCount / opensCount);
        }
    }
}
