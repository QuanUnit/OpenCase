using Features.Cases.Configs;
using Shared.Tools.Colors;
using UnityEngine;

namespace Features.Cases.Editor.AccentColors
{
    [CreateAssetMenu(menuName = "Configs/Cases/" + nameof(CaseAccentColorsConfig), fileName = nameof(CaseAccentColorsConfig))]
    public class CaseAccentColorsConfig : ScriptableObject
    {
        [SerializeField] private AllCasesConfig _allCases;
        [SerializeField] private DominantColorSettings _settings = DominantColorSettings.Default;
        [SerializeField] private Color _fallbackColor = new Color32(0xBE, 0xC8, 0xD7, 0xFF);

        public AllCasesConfig AllCases => _allCases;
        public DominantColorSettings Settings => _settings;
        public Color FallbackColor => _fallbackColor;
    }
}
