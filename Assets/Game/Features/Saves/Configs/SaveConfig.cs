using UnityEngine;

namespace Features.Saves.Configs
{
    [CreateAssetMenu(menuName = "Configs/Saves/" + nameof(SaveConfig), fileName = nameof(SaveConfig))]
    public class SaveConfig : ScriptableObject
    {
        public float MinInterval => _minInterval;
        public string MainFileName => _mainFileName;
        public string BackupFileName => _backupFileName;
        public string TemporaryFileName => _temporaryFileName;

        [SerializeField] private float _minInterval = 1f;
        [SerializeField] private string _mainFileName = "save.json";
        [SerializeField] private string _backupFileName = "save.bak";
        [SerializeField] private string _temporaryFileName = "save.tmp";
    }
}
