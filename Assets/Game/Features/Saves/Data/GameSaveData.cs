using System;
using System.Collections.Generic;

namespace Features.Saves.Data
{
    [Serializable]
    public class GameSaveData
    {
        public int Version;
        public WalletSaveData Wallet;
        public InventorySaveData Inventory;
        public ShowcaseSaveData Showcase;
        public List<FreeOpeningSaveData> FreeOpenings;
        public LevelsSaveData Levels;
    }
}
