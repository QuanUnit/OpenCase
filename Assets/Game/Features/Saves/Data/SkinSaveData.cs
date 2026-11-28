using System;

namespace Features.Saves.Data
{
    [Serializable]
    public class SkinSaveData
    {
        public string ConfigId;
        public string InstanceId;
        public float FloatValue;
        public bool IsStatTrak;
        public bool IsSouvenir;
    }
}
