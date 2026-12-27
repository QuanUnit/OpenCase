using UnityEngine;

namespace Shared.UI.Layout.Orientation
{
    [CreateAssetMenu(menuName = "Configs/Shared/" + nameof(OrientationLayoutConfig), fileName = nameof(OrientationLayoutConfig))]
    public class OrientationLayoutConfig : ScriptableObject
    {
        public float PortraitMaxAspect => _portraitMaxAspect;

        [SerializeField, Min(0f)] private float _portraitMaxAspect = 1f;
        [SerializeField] private Vector2 _landscapeReferenceResolution = new Vector2(1920f, 1080f);
        [SerializeField] private Vector2 _portraitReferenceResolution = new Vector2(720f, 1560f);

        public Vector2 GetReferenceResolution(LayoutOrientation orientation)
        {
            return orientation == LayoutOrientation.Portrait ? _portraitReferenceResolution : _landscapeReferenceResolution;
        }
    }
}
