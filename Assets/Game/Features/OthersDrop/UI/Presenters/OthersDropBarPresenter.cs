using Features.Inventory.Services;
using Features.OthersDrop.UI.Panels;
using QCore.Tools.Timers;
using QCore.UISystem.Presenters;
using Features.Skins.Data;
using Features.Skins.Services;
using Features.Skins.Configs;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Features.OthersDrop.UI.Presenters
{
    public class OthersDropBarPresenter : PanelPresenter<OthersDropBar>
    {
        private readonly ISkinsDatabaseService _skinsDatabaseService;
        private readonly ISkinCardDataFactory _skinCardDataFactory;
        private readonly ISkinFactory _skinFactory;
        
        private const float MinCooldown = 0.5f;
        private const float MaxCooldown = 2f;

        private AsyncTimer _asyncTimer;

        public OthersDropBarPresenter(ISkinsDatabaseService skinsDatabaseService, ISkinCardDataFactory skinCardDataFactory, ISkinFactory skinFactory)
        {
            _skinsDatabaseService = skinsDatabaseService;
            _skinCardDataFactory = skinCardDataFactory;
            _skinFactory = skinFactory;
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
            var skinConfig = _skinsDatabaseService.GetRandomSkinConfig();
            var skin = _skinFactory.CreateRandom(skinConfig);
            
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
            return Random.Range(MinCooldown, MaxCooldown);
        }
    }
}