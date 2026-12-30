using System;
using Features.Levels.Configs;
using Features.Levels.Services;
using Features.Levels.UI.Panels;
using Features.Levels.UI.Presenters;
using Shared.UI.PanelPresenters;
using UnityEngine;
using Zenject;

namespace Features.Levels.Installers
{
    public class LevelsInstaller : MonoInstaller
    {
        [SerializeField] private LevelsConfig _levelsConfig;
        [SerializeField] private LevelBadgeConfig _levelBadgeConfig;

        public override void InstallBindings()
        {
            Container.BindInstance(_levelsConfig).AsSingle();
            Container.BindInstance(_levelBadgeConfig).AsSingle();
            Container.Bind(typeof(ILevelService), typeof(IDisposable)).To<LevelService>().AsSingle();
            Container.Bind(typeof(LevelAnnouncer), typeof(ITickable), typeof(IDisposable)).To<LevelAnnouncer>().AsSingle();

            Container.BindPanelPresenter<LevelUpPopup, LevelUpPopupPresenter>();
            Container.BindPanelPresenter<ProfilePopup, ProfilePopupPresenter>();
        }
    }
}
