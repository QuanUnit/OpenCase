using System;
using Features.Levels.Data;
using Features.Levels.Services;
using Features.Saves.Data;

namespace Features.Saves.Services.Sections
{
    public class LevelsSave : ISaveReader, ISaveWriter, IDisposable
    {
        public event Action<SaveUrgency> Changed;

        private readonly ILevelService _levelService;

        public LevelsSave(ILevelService levelService)
        {
            _levelService = levelService;

            _levelService.Changed += LevelsChangedHandle;
        }

        public void Dispose()
        {
            _levelService.Changed -= LevelsChangedHandle;
        }

        public void Write(GameSaveData data)
        {
            var snapshot = _levelService.CreateSnapshot();

            data.Levels = new LevelsSaveData
            {
                TotalExperience = snapshot.TotalExperience,
                LastRewardedLevel = snapshot.LastRewardedLevel
            };
        }

        public void Read(GameSaveData data)
        {
            if (data.Levels == null)
            {
                _levelService.Reset();

                return;
            }

            _levelService.Restore(new LevelsSnapshot(data.Levels.TotalExperience, data.Levels.LastRewardedLevel));
        }

        private void LevelsChangedHandle()
        {
            Changed?.Invoke(SaveUrgency.Regular);
        }
    }
}
