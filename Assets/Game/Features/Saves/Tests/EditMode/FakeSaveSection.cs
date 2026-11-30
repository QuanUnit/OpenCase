using System;
using Features.Saves.Data;
using Features.Saves.Services;

namespace Features.Saves.Tests.EditMode
{
    public class FakeSaveSection : ISaveReader, ISaveWriter
    {
        public event Action<SaveUrgency> Changed;

        public long BalanceCents { get; set; }
        public int ReadCount { get; private set; }

        public void Write(GameSaveData data)
        {
            data.Wallet = new WalletSaveData
            {
                BalanceCents = BalanceCents
            };
        }

        public void Read(GameSaveData data)
        {
            ReadCount++;
            BalanceCents = data.Wallet.BalanceCents;
        }

        public void RaiseChanged(SaveUrgency urgency = SaveUrgency.Regular)
        {
            Changed?.Invoke(urgency);
        }
    }
}
