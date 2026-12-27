using System;
using System.Linq;
using UnityEngine;

namespace Shared.UI.Layout.Orientation
{
    [DisallowMultipleComponent]
    public class OrientationPlacementSet : OrientationAdapter
    {
        [SerializeField] private Entry[] _entries = Array.Empty<Entry>();
        [SerializeField] private GameObject[] _portraitObjects = Array.Empty<GameObject>();

        public override void Apply(LayoutOrientation orientation)
        {
            var isPortrait = orientation == LayoutOrientation.Portrait;

            if (isPortrait == true)
            {
                SetPortraitObjectsActive(true);
            }

            var entries = _entries
                .OrderBy(entry => entry.GetPlacement(orientation).SiblingIndex)
                .ToList();

            var isPlaced = entries.All(entry => entry.IsPlaced(orientation));

            if (isPlaced == false)
            {
                foreach (var entry in entries)
                {
                    entry.Target.SetParent(entry.GetPlacement(orientation).Parent, false);
                    entry.Target.SetAsLastSibling();
                }

                foreach (var entry in entries)
                {
                    entry.Target.SetSiblingIndex(entry.GetPlacement(orientation).SiblingIndex);
                }
            }

            foreach (var entry in entries)
            {
                entry.GetPlacement(orientation).Rect.Apply(entry.Target);
            }

            if (isPortrait == false)
            {
                SetPortraitObjectsActive(false);
            }
        }

        public override void Capture(LayoutOrientation orientation)
        {
            foreach (var entry in _entries)
            {
                var placement = entry.GetPlacement(orientation);

                placement.Parent = (RectTransform)entry.Target.parent;
                placement.SiblingIndex = entry.Target.GetSiblingIndex();
                placement.Rect.Capture(entry.Target);
            }
        }

        private void SetPortraitObjectsActive(bool isActive)
        {
            foreach (var portraitObject in _portraitObjects)
            {
                portraitObject.SetActive(isActive);
            }
        }

        [Serializable]
        private class Entry
        {
            public RectTransform Target => _target;

            [SerializeField] private RectTransform _target;
            [SerializeField] private Placement _landscape = new Placement();
            [SerializeField] private Placement _portrait = new Placement();

            public Placement GetPlacement(LayoutOrientation orientation)
            {
                return orientation == LayoutOrientation.Portrait ? _portrait : _landscape;
            }

            public bool IsPlaced(LayoutOrientation orientation)
            {
                var placement = GetPlacement(orientation);

                return _target.parent == placement.Parent && _target.GetSiblingIndex() == placement.SiblingIndex;
            }
        }

        [Serializable]
        private class Placement
        {
            public RectTransform Parent;
            public int SiblingIndex;
            public OrientationRectProfile Rect = new OrientationRectProfile();
        }
    }
}
