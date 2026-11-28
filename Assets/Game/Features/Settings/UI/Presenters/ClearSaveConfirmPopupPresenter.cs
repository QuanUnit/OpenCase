using Features.Settings.Services;
using Features.Settings.UI.Panels;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;

namespace Features.Settings.UI.Presenters
{
    public class ClearSaveConfirmPopupPresenter : PanelPresenter<ClearSaveConfirmPopup>
    {
        private readonly IUIPanelsService _uiPanelsService;
        private readonly IProgressResetter _progressResetter;

        public ClearSaveConfirmPopupPresenter(IUIPanelsService uiPanelsService, IProgressResetter progressResetter)
        {
            _uiPanelsService = uiPanelsService;
            _progressResetter = progressResetter;
        }

        protected override void StartPresentingInternal()
        {
            Panel.ConfirmClickHandle += ConfirmClickHandle;
            Panel.CancelClickHandle += CancelClickHandle;
        }

        protected override void StopPresentingInternal()
        {
            Panel.ConfirmClickHandle -= ConfirmClickHandle;
            Panel.CancelClickHandle -= CancelClickHandle;
        }

        private void ConfirmClickHandle()
        {
            _uiPanelsService.Close<ClearSaveConfirmPopup>();

            _progressResetter.Reset();
        }

        private void CancelClickHandle()
        {
            _uiPanelsService.Close<ClearSaveConfirmPopup>();
        }
    }
}
