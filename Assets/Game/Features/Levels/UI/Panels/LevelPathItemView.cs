using Features.Levels.UI.Views;
using Shared.ContentLoading;
using Shared.UI.Theme;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Levels.UI.Panels
{
    public class LevelPathItemView : MonoBehaviour
    {
        [SerializeField] private LevelBadgeGraphic _badge;
        [SerializeField] private Image _ring;
        [SerializeField] private TMP_Text _level;
        [SerializeField] private string _levelFormat = "LVL {0}";
        [SerializeField] private TMP_Text _name;
        [SerializeField] private AsyncImage _icon;
        [SerializeField] private UiColorToken _ringColor = UiColorToken.StrokeStrong;
        [SerializeField] private UiTheme _theme;

        public void SetView(int level, string caseName, bool isRound, ContentImageSource icon)
        {
            _badge.SetLevel(level);
            _level.text = string.Format(_levelFormat, level);
            _name.text = caseName;
            _icon.Bind(icon);

            _name.color = isRound == true ? _theme.AccentLight : _theme.TextPrimary;
            _ring.color = isRound == true ? _theme.AccentLight : _theme.GetColor(_ringColor);
        }
    }
}
