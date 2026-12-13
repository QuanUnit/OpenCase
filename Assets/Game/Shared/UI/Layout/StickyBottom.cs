using UnityEngine;

namespace Shared.UI.Layout
{
    [DisallowMultipleComponent]
    public class StickyBottom : MonoBehaviour
    {
        [SerializeField] private RectTransform _target;
        [SerializeField] private RectTransform _placeholder;

        private readonly Vector3[] _corners = new Vector3[4];

        private void OnEnable()
        {
            Canvas.willRenderCanvases += WillRenderCanvasesHandle;
        }

        private void OnDisable()
        {
            Canvas.willRenderCanvases -= WillRenderCanvasesHandle;
        }

        private void WillRenderCanvasesHandle()
        {
            Refresh();
        }

        public void Refresh()
        {
            var bounds = (RectTransform)_target.parent;

            _placeholder.GetWorldCorners(_corners);

            var placeholderBottom = bounds.InverseTransformPoint(_corners[0]).y;
            var offset = Mathf.Max(0f, placeholderBottom - bounds.rect.yMin);
            var position = _target.anchoredPosition;

            if (Mathf.Approximately(position.y, offset) == true)
            {
                return;
            }

            position.y = offset;
            _target.anchoredPosition = position;
        }
    }
}
