using Features.Settings.UI.Panels;
using Features.Settings.UI.Presenters;
using Shared.UI.PanelPresenters;
using Zenject;

namespace Features.Settings.Installers
{
    public class SettingsInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindPanelPresenter<SettingsPanel, SettingsPanelPresenter>();
            Container.BindPanelPresenter<ClearSaveConfirmPopup, ClearSaveConfirmPopupPresenter>();
        }
    }
}
