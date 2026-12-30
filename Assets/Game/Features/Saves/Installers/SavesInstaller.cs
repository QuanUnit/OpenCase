using System;
using Features.Saves.Configs;
using Features.Saves.Migrations;
using Features.Saves.Services;
using Features.Saves.Services.Sections;
using Features.Saves.Storage;
using Shared.Lifecycle;
using UnityEngine;
using Zenject;

namespace Features.Saves.Installers
{
    public class SavesInstaller : MonoInstaller
    {
        [SerializeField] private SaveConfig _saveConfig;

        public override void InstallBindings()
        {
            Container.BindInstance(_saveConfig).AsSingle();

            Container.Bind<ISaveStorage>().To<FileSaveStorage>().AsSingle().WithArguments(Application.persistentDataPath);
            Container.Bind<SaveMigrator>().AsSingle();

            Container.Bind(typeof(ISaveReader), typeof(ISaveWriter), typeof(IDisposable)).To<WalletSave>().AsSingle();
            Container.Bind(typeof(ISaveReader), typeof(ISaveWriter), typeof(IDisposable)).To<InventorySave>().AsSingle();
            Container.Bind(typeof(ISaveReader), typeof(ISaveWriter), typeof(IDisposable)).To<ShowcaseSave>().AsSingle();
            Container.Bind(typeof(ISaveReader), typeof(ISaveWriter), typeof(IDisposable)).To<FreeOpeningsSave>().AsSingle();
            Container.Bind(typeof(ISaveReader), typeof(ISaveWriter), typeof(IDisposable)).To<LevelsSave>().AsSingle();

            Container.Bind<ISaveService>().To<SaveService>().AsSingle();
            Container.Bind<ISaveClock>().To<RealtimeSaveClock>().AsSingle();
            Container.Bind(typeof(IAutoSaver), typeof(ISaveCheckpoint), typeof(ILateTickable), typeof(IDisposable)).To<AutoSaver>().AsSingle();
        }
    }
}
