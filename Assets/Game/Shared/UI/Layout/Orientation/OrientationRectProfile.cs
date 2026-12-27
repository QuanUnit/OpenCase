using System;
using UnityEngine;

namespace Shared.UI.Layout.Orientation
{
    [Serializable]
    public class OrientationRectProfile
    {
        [SerializeField] private Vector2 _anchorMin;
        [SerializeField] private Vector2 _anchorMax;
        [SerializeField] private Vector2 _pivot;
        [SerializeField] private Vector2 _anchoredPosition;
        [SerializeField] private Vector2 _sizeDelta;

        public void Apply(RectTransform target)
        {
            target.anchorMin = _anchorMin;
            target.anchorMax = _anchorMax;
            target.pivot = _pivot;
            target.anchoredPosition = _anchoredPosition;
            target.sizeDelta = _sizeDelta;
        }

        public void Capture(RectTransform target)
        {
            _anchorMin = target.anchorMin;
            _anchorMax = target.anchorMax;
            _pivot = target.pivot;
            _anchoredPosition = target.anchoredPosition;
            _sizeDelta = target.sizeDelta;
        }
    }
}
