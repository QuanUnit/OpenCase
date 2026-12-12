using System.Collections.Generic;
using Features.Inventory.Services;
using Features.OthersDrop.Configs;
using Features.OthersDrop.Services;
using Features.OthersDrop.UI.Panels;
using Features.OthersDrop.UI.Views;
using Features.Skins.Data;
using QCore.Tools.Timers;
using QCore.UISystem.Presenters;
using Shared.Economy;
using Shared.Tools.Random;

namespace Features.OthersDrop.UI.Presenters
{
    public class OthersDropBarPresenter : PanelPresenter<OthersDropBar>
    {
        private readonly IOthersDropGenerator _generator;
        private readonly ISkinCardDataFactory _skinCardDataFactory;
        private readonly ISkinRevealNotifier _skinRevealNotifier;
        private readonly IRandomSource _random;
        private readonly OthersDropConfig _config;

        private AsyncTimer _asyncTimer;

        public OthersDropBarPresenter(
            IOthersDropGenerator generator,
            ISkinCardDataFactory skinCardDataFactory,
            ISkinRevealNotifier skinRevealNotifier,
            IRandomSource random,
            OthersDropConfig config)
        {
            _generator = generator;
            _skinCardDataFactory = skinCardDataFactory;
            _skinRevealNotifier = skinRevealNotifier;
            _random = random;
            _config = config;
        }

        protected override void StartPresentingInternal()
        {
            _asyncTimer = new AsyncTimer(1f, AsyncTimer.TypeTimer.Single);

            _asyncTimer.ChangeDuration(GetRandomCooldown());
            _asyncTimer.Launch();
            _asyncTimer.OnComplete += TimerCompleteHandle;
            _skinRevealNotifier.Revealed += SkinsRevealHandle;
        }

        protected override void StopPresentingInternal()
        {
            _asyncTimer.Stop();
            _asyncTimer.OnComplete -= TimerCompleteHandle;
            _skinRevealNotifier.Revealed -= SkinsRevealHandle;
        }

        private void TimerCompleteHandle(AsyncTimer sender)
        {
            _asyncTimer.ChangeDuration(GetRandomCooldown());
            _asyncTimer.Launch();
            AddOthersSkin();
        }

        private void SkinsRevealHandle(IReadOnlyList<Skin> skins)
        {
            var mostExpensiveSkin = GetMostExpensive(skins);

            if (mostExpensiveSkin.Price <= MoneyMath.FromUnits(_config.MinDropPrice))
            {
                return;
            }

            Panel.AddItem(mostExpensiveSkin, ConfigurePlayerItem);
        }

        private void AddOthersSkin()
        {
            if (_generator.TryNext(out var skin) == false)
            {
                return;
            }

            Panel.AddItem(skin, ConfigureOthersItem);
        }

        private void ConfigureOthersItem(Skin skin, OthersDropItem item)
        {
            ConfigureItem(skin, item, false);
        }

        private void ConfigurePlayerItem(Skin skin, OthersDropItem item)
        {
            ConfigureItem(skin, item, true);
        }

        private void ConfigureItem(Skin skin, OthersDropItem item, bool isPlayerDrop)
        {
            var data = _skinCardDataFactory.Create(skin);

            item.SetData(data, isPlayerDrop);

            if (data.Loudness == SkinCardLoudness.Loud)
            {
                item.PlayAppear();
            }
        }

        private Skin GetMostExpensive(IReadOnlyList<Skin> skins)
        {
            var mostExpensiveSkin = skins[0];

            for (var i = 1; i < skins.Count; i++)
            {
                if (skins[i].Price > mostExpensiveSkin.Price)
                {
                    mostExpensiveSkin = skins[i];
                }
            }

            return mostExpensiveSkin;
        }

        private float GetRandomCooldown()
        {
            return _random.Range(_config.MinCooldown, _config.MaxCooldown);
        }
    }
}
