using System;
using UnityEngine;

namespace Features.Levels.Data
{
    [Serializable]
    public class LevelBadgePalette
    {
        public Color Background => _background;

        [SerializeField] private string _name;
        [SerializeField] private Color _bodyDark;
        [SerializeField] private Color _bodyLight;
        [SerializeField] private Color _trimDark;
        [SerializeField] private Color _trimLight;
        [SerializeField] private Color _centerDark;
        [SerializeField] private Color _centerLight;
        [SerializeField] private Color _background;

        public Color GetColor(LevelBadgeRole role, float shade)
        {
            switch (role)
            {
                case LevelBadgeRole.Body:
                    return Color.Lerp(_bodyDark, _bodyLight, shade);
                case LevelBadgeRole.Trim:
                    return Color.Lerp(_trimDark, _trimLight, shade);
                case LevelBadgeRole.Center:
                    return Color.Lerp(_centerDark, _centerLight, shade);
                default:
                    throw new ArgumentOutOfRangeException(nameof(role), role, null);
            }
        }
    }
}
