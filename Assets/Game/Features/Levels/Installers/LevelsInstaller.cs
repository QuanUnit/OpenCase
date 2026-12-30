using System;
using Features.Levels.Configs;
using Features.Levels.Services;
using UnityEngine;
using Zenject;

namespace Features.Levels.Installers
{
    public class LevelsInstaller : MonoInstaller
    {
        [SerializeField] private LevelsConfig _levelsConfig;

        public override void InstallBindings()
        {
            Container.BindInstance(_levelsConfig).AsSingle();
            Container.Bind(typeof(ILevelService), typeof(IDisposable)).To<LevelService>().AsSingle();
        }
    }
}
