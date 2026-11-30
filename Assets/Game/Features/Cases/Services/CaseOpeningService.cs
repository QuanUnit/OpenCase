using System.Collections.Generic;
using Features.Cases.Data;
using Features.Inventory.Services;
using Features.Skins.Data;
using Features.Skins.Services;
using Features.Wallet.Services;
using Shared.Economy;
using Shared.Tools.Random;

namespace Features.Cases.Services
{
    public class CaseOpeningService : ICaseOpeningService
    {
        private readonly ICasesDatabaseService _casesDatabaseService;
        private readonly ISkinFactory _skinFactory;
        private readonly IInventoryService _inventoryService;
        private readonly IWallet<Money> _wallet;
        private readonly IRandomSource _random;

        public CaseOpeningService(ICasesDatabaseService casesDatabaseService, ISkinFactory skinFactory, IInventoryService inventoryService, IWallet<Money> wallet, IRandomSource random)
        {
            _casesDatabaseService = casesDatabaseService;
            _skinFactory = skinFactory;
            _inventoryService = inventoryService;
            _wallet = wallet;
            _random = random;
        }

        public Money GetTotalPrice(CaseId caseId, int count)
        {
            var caseConfig = _casesDatabaseService.GetCaseById(caseId);

            return MoneyMath.FromUnits(caseConfig.Price) * count;
        }

        public bool CanOpen(CaseId caseId, int count)
        {
            return _wallet.IsEnoughForSpend(GetTotalPrice(caseId, count));
        }

        public bool TryOpen(CaseId caseId, int count, out IReadOnlyList<Skin> skins)
        {
            var totalPrice = GetTotalPrice(caseId, count);

            if (_wallet.IsEnoughForSpend(totalPrice) == false)
            {
                skins = null;

                return false;
            }

            var caseConfig = _casesDatabaseService.GetCaseById(caseId);
            var created = new List<Skin>(count);

            for (var index = 0; index < count; index++)
            {
                var skinConfig = caseConfig.SkinsMapEntries.GetRandom(_random);

                created.Add(_skinFactory.CreateRandom(skinConfig));
            }

            _wallet.Spend(totalPrice);
            _inventoryService.AddRange(created);

            skins = created;

            return true;
        }
    }
}
