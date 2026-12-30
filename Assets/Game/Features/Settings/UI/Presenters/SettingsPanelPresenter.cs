using Features.Settings.UI.Panels;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;

namespace Features.Settings.UI.Presenters
{
    public class SettingsPanelPresenter : PanelPresenter<SettingsPanel>
    {
        private readonly IUIPanelsService _uiPanelsService;

        public SettingsPanelPresenter(IUIPanelsService uiPanelsService)
        {
            _uiPanelsService = uiPanelsService;
        }

        protected override void StartPresentingInternal()
        {
            Panel.ClearSaveClickHandle += ClearSaveClickHandle;
            Panel.CloseClickHandle += CloseClickHandle;
        }

        protected override void StopPresentingInternal()
        {
            Panel.ClearSaveClickHandle -= ClearSaveClickHandle;
            Panel.CloseClickHandle -= CloseClickHandle;

            _uiPanelsService.Close<ClearSaveConfirmPopup>();
        }

        private void ClearSaveClickHandle()
        {
            _uiPanelsService.Open(() => Panel.ClearSaveConfirmPopup);
        }

        private void CloseClickHandle()
        {
            _uiPanelsService.Close<SettingsPanel>();
        }
    }
}
