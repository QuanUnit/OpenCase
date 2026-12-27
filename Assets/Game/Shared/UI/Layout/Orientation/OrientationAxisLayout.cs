using System;
using UnityEngine;

namespace Shared.UI.Layout.Orientation
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AxisLayoutGroup))]
    public class OrientationAxisLayout : OrientationAdapter
    {
        [SerializeField] private Profile _landscape = new Profile();
        [SerializeField] private Profile _portrait = new Profile();

        public override void Apply(LayoutOrientation orientation)
        {
            var group = GetComponent<AxisLayoutGroup>();
            var profile = GetProfile(orientation);

            group.Axis = profile.Axis;
            group.padding = new RectOffset(profile.PaddingLeft, profile.PaddingRight, profile.PaddingTop, profile.PaddingBottom);
            group.spacing = profile.Spacing;
            group.childAlignment = profile.ChildAlignment;
            group.childControlWidth = profile.IsControllingWidth;
            group.childControlHeight = profile.IsControllingHeight;
            group.childForceExpandWidth = profile.IsExpandingWidth;
            group.childForceExpandHeight = profile.IsExpandingHeight;
            group.reverseArrangement = profile.IsReversed;
        }

        public override void Capture(LayoutOrientation orientation)
        {
            var group = GetComponent<AxisLayoutGroup>();
            var profile = GetProfile(orientation);

            profile.Axis = group.Axis;
            profile.PaddingLeft = group.padding.left;
            profile.PaddingRight = group.padding.right;
            profile.PaddingTop = group.padding.top;
            profile.PaddingBottom = group.padding.bottom;
            profile.Spacing = group.spacing;
            profile.ChildAlignment = group.childAlignment;
            profile.IsControllingWidth = group.childControlWidth;
            profile.IsControllingHeight = group.childControlHeight;
            profile.IsExpandingWidth = group.childForceExpandWidth;
            profile.IsExpandingHeight = group.childForceExpandHeight;
            profile.IsReversed = group.reverseArrangement;
        }

        private Profile GetProfile(LayoutOrientation orientation)
        {
            return orientation == LayoutOrientation.Portrait ? _portrait : _landscape;
        }

        [Serializable]
        private class Profile
        {
            public RectTransform.Axis Axis;
            public int PaddingLeft;
            public int PaddingRight;
            public int PaddingTop;
            public int PaddingBottom;
            public float Spacing;
            public TextAnchor ChildAlignment;
            public bool IsControllingWidth;
            public bool IsControllingHeight;
            public bool IsExpandingWidth;
            public bool IsExpandingHeight;
            public bool IsReversed;
        }
    }
}
