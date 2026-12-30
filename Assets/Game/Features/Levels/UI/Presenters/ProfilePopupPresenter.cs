using Features.Cases.Services;
using Features.Levels.Configs;
using Features.Levels.Services;
using Features.Levels.UI.Panels;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;
using Shared.ContentLoading;

namespace Features.Levels.UI.Presenters
{
    public class ProfilePopupPresenter : PanelPresenter<ProfilePopup>
    {
        private readonly IUIPanelsService _panelsService;
        private readonly ILevelService _levelService;
        private readonly LevelAnnouncer _levelAnnouncer;
        private readonly ICasesDatabaseService _casesDatabaseService;
        private readonly IContentLoader _contentLoader;
        private readonly LevelBadgeConfig _badgeConfig;

        public ProfilePopupPresenter(IUIPanelsService panelsService, ILevelService levelService, LevelAnnouncer levelAnnouncer, ICasesDatabaseService casesDatabaseService, IContentLoader contentLoader, LevelBadgeConfig badgeConfig)
        {
            _panelsService = panelsService;
            _levelService = levelService;
            _levelAnnouncer = levelAnnouncer;
            _casesDatabaseService = casesDatabaseService;
            _contentLoader = contentLoader;
            _badgeConfig = badgeConfig;
        }

        protected override void StartPresentingInternal()
        {
            Panel.CloseClicked += CloseClickHandle;
            _levelAnnouncer.AnnouncedChanged += AnnouncedChangeHandle;

            Refresh();
        }

        private void Refresh()
        {
            var progress = _levelAnnouncer.Announced;

            Panel.SetLevel(progress.Level, _badgeConfig.GetBackground(progress.Level));
            Panel.SetExperience(progress.Experience, progress.ExperienceSize);

            for (var index = 0; index < Panel.PathItems.Count; index++)
            {
                SetPathItem(Panel.PathItems[index], progress.Level + index + 1);
            }
        }

        private void SetPathItem(LevelPathItemView item, int level)
        {
            var caseConfig = _casesDatabaseService.GetCaseById(_levelService.GetReward(level).CaseId);
            var icon = new ContentImageSource(_contentLoader, caseConfig.ContextData.SpriteSource);

            item.SetView(level, caseConfig.Name, _badgeConfig.IsRoundLevel(level), icon);
        }

        private void AnnouncedChangeHandle()
        {
            Refresh();
        }

        private void CloseClickHandle()
        {
            _panelsService.Close<ProfilePopup>();
        }

        protected override void StopPresentingInternal()
        {
            Panel.CloseClicked -= CloseClickHandle;
            _levelAnnouncer.AnnouncedChanged -= AnnouncedChangeHandle;
        }
    }
}
