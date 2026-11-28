using System;
using Features.Saves.Data;
using Features.Saves.Services;

namespace Features.Saves.Tests.EditMode
{
    public class FakeSaveSection : ISaveReader, ISaveWriter
    {
        public event Action Changed;

        public float Balance { get; set; }
        public int ReadCount { get; private set; }

        public void Write(GameSaveData data)
        {
            data.Wallet = new WalletSaveData
            {
                Balance = Balance
            };
        }

        public void Read(GameSaveData data)
        {
            ReadCount++;
            Balance = data.Wallet.Balance;
        }

        public void RaiseChanged()
        {
            Changed?.Invoke();
        }
    }
}
