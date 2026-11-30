using System.Linq;
using Features.Inventory.Services;
using Features.Skins.Data;
using Features.Wallet.Services;
using Kernel.Flow.States;
using NUnit.Framework;
using Shared.Economy;
using Shared.Identifiers;

namespace Kernel.Tests.EditMode
{
    public class SettingPersistentWithoutSaveStateTests
    {
        private const float DefaultValue = 250f;

        [Test]
        public void Apply_Empty_SetsDefaultBalance()
        {
            var config = new SoftCurrencyWalletConfigBuilder().WithDefaultValue(DefaultValue).Build();
            var wallet = new SoftCurrencyWallet();
            var inventory = new InventoryService();
            var state = new SettingPersistentWithoutSaveState(config, wallet, inventory);

            state.Apply();

            Assert.AreEqual(MoneyMath.FromUnits(DefaultValue), wallet.Current);
        }

        [Test]
        public void Apply_NonEmptyState_ResetsToDefaults()
        {
            var config = new SoftCurrencyWalletConfigBuilder().WithDefaultValue(DefaultValue).Build();
            var wallet = new SoftCurrencyWallet();
            wallet.Add(new Money(50000));
            var inventory = new InventoryService();
            inventory.Add(CreateSkin());
            inventory.Add(CreateSkin());
            var state = new SettingPersistentWithoutSaveState(config, wallet, inventory);

            state.Apply();

            Assert.AreEqual(MoneyMath.FromUnits(DefaultValue), wallet.Current);
            Assert.AreEqual(0, inventory.AllSkins.Count());
        }

        private Skin CreateSkin()
        {
            return new Skin(EntityIds.CreateUnique<SkinId>("TestSkin"), EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), 0.1f, new Money(500), false, false);
        }
    }
}
