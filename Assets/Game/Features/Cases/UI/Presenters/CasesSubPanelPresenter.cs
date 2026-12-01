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
        
        private Panel _openedChildPanel;

        public CasesSubPanelPresenter(IUIPanelsService panelsService, ICasesDatabaseService casesDatabaseService, IContentLoader contentLoader)
        {
            _panelsService = panelsService;
            _casesDatabaseService = casesDatabaseService;
            _contentLoader = contentLoader;
        }
        
        protected override void StartPresentingInternal()
        {
            Panel.CaseOpenClicked += CaseOpenClickHandle;
            
            Panel.CreateCasesViews(_casesDatabaseService.AllCases, CreateIconSource);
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
        }
    }
}