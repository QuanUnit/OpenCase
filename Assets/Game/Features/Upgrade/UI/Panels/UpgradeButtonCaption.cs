using Shared.UI.Layout.Orientation;
using TMPro;
using UnityEngine;

namespace Features.Upgrade.UI.Panels
{
    public class UpgradeButtonCaption : MonoBehaviour, IOrientationRefreshable
    {
        [SerializeField] private TMP_Text _label;
        [SerializeField] private string _text = "UPGRADE";
        [SerializeField] private string _chanceSuffixFormat = " · {0}";

        private string _chanceText;
        private bool _isPortrait;

        private void OnEnable()
        {
            var orientationRoot = GetComponentInParent<OrientationRoot>(true);

            if (orientationRoot == null)
            {
                return;
            }

            _isPortrait = orientationRoot.Current == LayoutOrientation.Portrait;
            Refresh();
        }

        public void SetChance(string chanceText)
        {
            _chanceText = chanceText;

            Refresh();
        }

        public void SetEmpty()
        {
            _chanceText = null;

            Refresh();
        }

        public void RefreshLayout(LayoutOrientation orientation, bool isOrientationChanged)
        {
            _isPortrait = orientation == LayoutOrientation.Portrait;

            Refresh();
        }

        private void Refresh()
        {
            var isChanceShown = _isPortrait == true && _chanceText != null;

            _label.text = isChanceShown == true ? _text + string.Format(_chanceSuffixFormat, _chanceText) : _text;
        }
    }
}
