using Features.Cases.UI.Panels;
using Features.Cases.Data;
using QCore.UISystem.Panels;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;
using Features.Cases.Configs;
using Features.Cases.Services;
using Shared.ContentLoading;

namespace Features.Cases.UI.Presenters
{
    public class CasesSubPanelPresenter : PanelPresenter<CasesSubPanel>
    {
        private readonly IUIPanelsService _panelsService;
        private readonly ICasesDatabaseService _casesDatabaseService;
        private readonly IContentLoader _contentLoader;
        private readonly IFreeCaseOpeningsService _freeCaseOpeningsService;
        
        private Panel _openedChildPanel;

        public CasesSubPanelPresenter(IUIPanelsService panelsService, ICasesDatabaseService casesDatabaseService, IContentLoader contentLoader, IFreeCaseOpeningsService freeCaseOpeningsService)
        {
            _panelsService = panelsService;
            _casesDatabaseService = casesDatabaseService;
            _contentLoader = contentLoader;
            _freeCaseOpeningsService = freeCaseOpeningsService;
        }
        
        protected override void StartPresentingInternal()
        {
            Panel.CaseOpenClicked += CaseOpenClickHandle;
            _freeCaseOpeningsService.Changed += FreeOpeningsChangeHandle;
            
            Panel.CreateCasesViews(_casesDatabaseService.AllCases, CreateIconSource);
            RefreshFreeCases();
        }

        private void FreeOpeningsChangeHandle()
        {
            RefreshFreeCases();
        }

        private void RefreshFreeCases()
        {
            Panel.SetFreeCases(_freeCaseOpeningsService.Items, _casesDatabaseService.GetCaseById, CreateIconSource);
        }

        private ContentImageSource CreateIconSource(CaseConfig caseConfig)
        {
            return new ContentImageSource(_contentLoader, caseConfig.ContextData.SpriteSource);
        }

        private void CaseOpenClickHandle(CaseId caseId)
        {
            var data = _panelsService.OpenWithPayload(() => Panel.CaseSpinSubPanel, caseId);
            _openedChildPanel = data.Panel;
        }

        protected override void StopPresentingInternal()
        {
            if (_openedChildPanel != null)
            {
                _panelsService.Close(_openedChildPanel.GetType());
            }
            
            Panel.CaseOpenClicked -= CaseOpenClickHandle;
            _freeCaseOpeningsService.Changed -= FreeOpeningsChangeHandle;
        }
    }
}