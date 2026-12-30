using System;
using System.Collections.Generic;
using Features.Levels.Data;
using Shared.Lifecycle;
using Zenject;

namespace Features.Levels.Services
{
    public class LevelAnnouncer : ITickable, IDisposable
    {
        private readonly ILevelService _levelService;
        private readonly IRevealGate _revealGate;
        private readonly List<LevelUp> _levelUps = new List<LevelUp>();

        private int _experience;

        public event Action AnnouncedChanged;

        public event Action<LevelNotice> Ready;

        public LevelProgress Announced { get; private set; }

        public LevelAnnouncer(ILevelService levelService, IRevealGate revealGate)
        {
            _levelService = levelService;
            _revealGate = revealGate;

            _levelService.ExperienceGained += ExperienceGainHandle;
            _levelService.LevelsGained += LevelsGainHandle;
            _levelService.Changed += LevelChangeHandle;

            RefreshAnnounced();
        }

        public void Dispose()
        {
            _levelService.ExperienceGained -= ExperienceGainHandle;
            _levelService.LevelsGained -= LevelsGainHandle;
            _levelService.Changed -= LevelChangeHandle;
        }

        public void Tick()
        {
            if (_experience == 0 || _revealGate.IsOpen == false)
            {
                return;
            }

            var notice = new LevelNotice(_experience, _levelUps.ToArray());

            Clear();

            AnnouncedChanged?.Invoke();
            Ready?.Invoke(notice);
        }

        public void Clear()
        {
            _experience = 0;
            _levelUps.Clear();

            RefreshAnnounced();
        }

        private void RefreshAnnounced()
        {
            Announced = new LevelProgress(_levelService.Level, _levelService.LevelExperience, _levelService.LevelExperienceSize);
        }

        private void ExperienceGainHandle(int experience)
        {
            _experience += experience;
        }

        private void LevelsGainHandle(IReadOnlyList<LevelUp> levelUps)
        {
            _levelUps.AddRange(levelUps);
        }

        private void LevelChangeHandle()
        {
            if (_experience == 0)
            {
                RefreshAnnounced();
            }
        }
    }
}
