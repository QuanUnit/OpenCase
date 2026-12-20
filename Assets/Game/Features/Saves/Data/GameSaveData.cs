using System;

namespace Features.Saves.Data
{
    [Serializable]
    public class GameSaveData
    {
        public int Version;
        public WalletSaveData Wallet;
        public InventorySaveData Inventory;
        public ShowcaseSaveData Showcase;
    }
}
