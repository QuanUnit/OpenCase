using System.Linq;
using Features.Cases.Data;
using Features.Cases.Services;
using Features.Levels.Configs;
using Features.Levels.Data;
using Features.Levels.UI.Panels;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;
using Shared.ContentLoading;

namespace Features.Levels.UI.Presenters
{
    public class LevelUpPopupPresenter : PanelPresenter<LevelUpPopup>, IPanelPresenterWithPayload<LevelUpRequest>
    {
        private readonly IUIPanelsService _panelsService;
        private readonly ICasesDatabaseService _casesDatabaseService;
        private readonly IContentLoader _contentLoader;
        private readonly LevelBadgeConfig _badgeConfig;

        private LevelUpRequest _request;

        public LevelUpPopupPresenter(IUIPanelsService panelsService, ICasesDatabaseService casesDatabaseService, IContentLoader contentLoader, LevelBadgeConfig badgeConfig)
        {
            _panelsService = panelsService;
            _casesDatabaseService = casesDatabaseService;
            _contentLoader = contentLoader;
            _badgeConfig = badgeConfig;
        }

        public void SetPayload(LevelUpRequest payload)
        {
            _request = payload;
        }

        protected override void StartPresentingInternal()
        {
            Panel.LaterClicked += LaterClickHandle;

            var last = _request.Last;

            SetRewards();
            Panel.Play(_request.LevelUps[0].Level - 1, last.Level, _badgeConfig.IsRoundLevel(last.Level), _badgeConfig.GetBackground(last.Level));
        }

        private void SetRewards()
        {
            if (_request.LevelUps.Count == 1)
            {
                var reward = _request.Last.Reward;

                Panel.SetReward(_casesDatabaseService.GetCaseById(reward.CaseId).Name, reward.Openings, CreateIconSource(reward.CaseId));

                return;
            }

            var icons = _request.LevelUps.Reverse().Select(levelUp => CreateIconSource(levelUp.Reward.CaseId)).ToList();

            Panel.SetRewards(icons, _request.LevelUps.Sum(levelUp => levelUp.Reward.Openings));
        }

        private ContentImageSource CreateIconSource(CaseId caseId)
        {
            return new ContentImageSource(_contentLoader, _casesDatabaseService.GetCaseById(caseId).ContextData.SpriteSource);
        }

        private void LaterClickHandle()
        {
            _panelsService.Close<LevelUpPopup>();
        }

        protected override void StopPresentingInternal()
        {
            Panel.LaterClicked -= LaterClickHandle;
        }
    }
}
