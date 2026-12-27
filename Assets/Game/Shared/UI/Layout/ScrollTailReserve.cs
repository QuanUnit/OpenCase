using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Shared.UI.Layout
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class ScrollTailReserve : UIBehaviour
    {
        [SerializeField] private LayoutElement _tail;
        [SerializeField] private RectTransform _anchor;
        [SerializeField] private VerticalLayoutGroup _content;

        public void Refresh()
        {
            var viewportHeight = ((RectTransform)transform).rect.height;
            var anchorHeight = LayoutUtility.GetPreferredHeight(_anchor);

            _tail.minHeight = Mathf.Max(0f, viewportHeight - anchorHeight - _content.spacing - _content.padding.bottom);
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            Refresh();
        }

        private void LateUpdate()
        {
            Refresh();
        }
    }
}
