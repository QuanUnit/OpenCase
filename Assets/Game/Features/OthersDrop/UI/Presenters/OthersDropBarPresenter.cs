using Features.Inventory.Services;
using Features.OthersDrop.Configs;
using Features.OthersDrop.Services;
using Features.OthersDrop.UI.Panels;
using Features.Skins.Data;
using QCore.Tools.Timers;
using QCore.UISystem.Presenters;
using Shared.Tools.Random;
using UnityEngine;

namespace Features.OthersDrop.UI.Presenters
{
    public class OthersDropBarPresenter : PanelPresenter<OthersDropBar>
    {
        private readonly IOthersDropGenerator _generator;
        private readonly ISkinCardDataFactory _skinCardDataFactory;
        private readonly IRandomSource _random;
        private readonly OthersDropConfig _config;

        private AsyncTimer _asyncTimer;

        public OthersDropBarPresenter(
            IOthersDropGenerator generator,
            ISkinCardDataFactory skinCardDataFactory,
            IRandomSource random,
            OthersDropConfig config)
        {
            _generator = generator;
            _skinCardDataFactory = skinCardDataFactory;
            _random = random;
            _config = config;
        }

        protected override void StartPresentingInternal()
        {
            _asyncTimer = new AsyncTimer(1f, AsyncTimer.TypeTimer.Single);

            _asyncTimer.ChangeDuration(GetRandomCooldown());
            _asyncTimer.Launch();
            _asyncTimer.OnComplete += TimerCompleteHandle;
        }

        private void TimerCompleteHandle(AsyncTimer sender)
        {
            _asyncTimer.ChangeDuration(GetRandomCooldown());
            _asyncTimer.Launch();
            AddSkinToPanel();
        }

        private void AddSkinToPanel()
        {
            var skin = _generator.Next();

            Panel.AddSkinView(skin, ConfigureSkinView);
        }

        private void ConfigureSkinView(Skin skin, SkinView view)
        {
            var presentation = _skinCardDataFactory.CreatePresentation(skin);

            view.SetView(new SkinView.Data()
            {
                Name = presentation.Name,
                RarityBar = presentation.RarityColor,
                SkinIcon = (Sprite)presentation.Config.ContextData.SpriteSource.Asset,
            });
        }

        protected override void StopPresentingInternal()
        {
            _asyncTimer.Stop();
            _asyncTimer.OnComplete -= TimerCompleteHandle;
        }

        private float GetRandomCooldown()
        {
            return _random.Range(_config.MinCooldown, _config.MaxCooldown);
        }
    }
}
