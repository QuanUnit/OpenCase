using System;
using System.Collections.Generic;
using System.Linq;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Saves.Data;
using Features.Skins.Data;
using Features.Skins.Services;
using UnityEngine;

namespace Features.Saves.Services.Sections
{
    public class InventorySave : ISaveReader, ISaveWriter, IDisposable
    {
        public event Action<SaveUrgency> Changed;

        private readonly IInventoryService _inventory;
        private readonly ISkinsDatabaseService _skinsDatabase;
        private readonly ISkinFactory _skinFactory;

        public InventorySave(IInventoryService inventory, ISkinsDatabaseService skinsDatabase, ISkinFactory skinFactory)
        {
            _inventory = inventory;
            _skinsDatabase = skinsDatabase;
            _skinFactory = skinFactory;

            _inventory.Changed += InventoryChangeHandle;
        }

        public void Dispose()
        {
            _inventory.Changed -= InventoryChangeHandle;
        }

        public void Write(GameSaveData data)
        {
            if (data.Inventory == null)
            {
                data.Inventory = new InventorySaveData();
            }

            data.Inventory.Skins = _inventory.AllSkins
                .Select(CreateRecord)
                .ToList();
        }

        public void Read(GameSaveData data)
        {
            if (data.Inventory == null)
            {
                return;
            }

            _inventory.Clear();

            var restored = new List<Skin>();
            var restoredIds = new HashSet<SkinInstanceId>();
            var records = data.Inventory.Skins ?? new List<SkinSaveData>();

            foreach (var record in records)
            {
                if (record == null)
                {
                    Debug.LogWarning("Save skipped null skin record");
                    continue;
                }

                if (string.IsNullOrEmpty(record.InstanceId) == true)
                {
                    Debug.LogWarning($"Save skipped skin with empty instance id (config {record.ConfigId})");
                    continue;
                }

                var instanceId = new SkinInstanceId(record.InstanceId);

                if (restoredIds.Contains(instanceId) == true)
                {
                    Debug.LogWarning($"Save skipped skin {record.InstanceId}: duplicate instance id");
                    continue;
                }

                var hasConfig = _skinsDatabase.TryGetSkinConfig(new SkinId(record.ConfigId), out var config);

                if (hasConfig == false)
                {
                    Debug.LogWarning($"Save skipped skin {record.InstanceId}: unknown config id {record.ConfigId}");
                    continue;
                }

                var skin = _skinFactory.Restore(
                    config,
                    instanceId,
                    record.FloatValue,
                    record.IsStatTrak,
                    record.IsSouvenir);

                restored.Add(skin);
                restoredIds.Add(instanceId);
            }

            _inventory.AddRange(restored);
        }

        private SkinSaveData CreateRecord(Skin skin)
        {
            return new SkinSaveData
            {
                ConfigId = skin.ConfigId.Value,
                InstanceId = skin.Id.Value,
                FloatValue = skin.FloatValue,
                IsStatTrak = skin.IsStatTrak,
                IsSouvenir = skin.IsSouvenir
            };
        }

        private void InventoryChangeHandle(InventoryChange change)
        {
            Changed?.Invoke(SaveUrgency.Immediate);
        }
    }
}
