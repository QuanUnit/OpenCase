using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Shared.UI.Layout
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class ContentHeightFitter : UIBehaviour
    {
        [SerializeField] private RectTransform _content;
        [SerializeField, Min(0f)] private float _chromeHeight;
        [SerializeField, Min(0f)] private float _margin;

        private bool _isRebuildPending;

        public void Refresh()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
            ApplyHeight();
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            _isRebuildPending = true;
            Refresh();
        }

        private void LateUpdate()
        {
            if (_isRebuildPending == true)
            {
                _isRebuildPending = false;
                Refresh();

                return;
            }

            ApplyHeight();
        }

        private void ApplyHeight()
        {
            var target = (RectTransform)transform;
            var availableHeight = ((RectTransform)target.parent).rect.height - _margin;
            var height = Mathf.Min(_chromeHeight + LayoutUtility.GetPreferredHeight(_content), availableHeight);

            target.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        }
    }
}
