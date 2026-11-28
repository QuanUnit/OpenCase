using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Features.Saves.Data;
using Features.Saves.Migrations;
using Features.Saves.Storage;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Features.Saves.Services
{
    public class SaveService : ISaveService
    {
        private readonly ISaveStorage _storage;
        private readonly SaveMigrator _migrator;
        private readonly List<ISaveReader> _readers;
        private readonly List<ISaveWriter> _writers;

        public SaveService(
            ISaveStorage storage,
            SaveMigrator migrator,
            List<ISaveReader> readers,
            List<ISaveWriter> writers)
        {
            _storage = storage;
            _migrator = migrator;
            _readers = readers;
            _writers = writers;
        }

        public async UniTask<GameSaveData> Load()
        {
            IReadOnlyList<string> candidates;

            try
            {
                candidates = await _storage.Load();
            }
            catch (Exception exception)
            {
                Debug.LogError($"Save storage load failed: {exception.Message}");

                return null;
            }

            for (var index = 0; index < candidates.Count; index++)
            {
                try
                {
                    var save = JObject.Parse(candidates[index]);
                    _migrator.Migrate(save, SaveFormat.CurrentVersion);

                    return save.ToObject<GameSaveData>();
                }
                catch (Exception exception)
                {
                    Debug.LogError($"Save candidate {index} is unusable: {exception.Message}");
                }
            }

            return null;
        }

        public void Apply(GameSaveData data)
        {
            foreach (var reader in _readers)
            {
                reader.Read(data);
            }
        }

        public async UniTask Save()
        {
            var data = new GameSaveData
            {
                Version = SaveFormat.CurrentVersion
            };

            foreach (var writer in _writers)
            {
                writer.Write(data);
            }

            var json = JsonConvert.SerializeObject(data);

            await _storage.Save(json);
        }

        public async UniTask Delete()
        {
            await _storage.Delete();
        }
    }
}
