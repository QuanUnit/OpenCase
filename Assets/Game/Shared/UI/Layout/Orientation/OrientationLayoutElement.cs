using System;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Layout.Orientation
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(LayoutElement))]
    public class OrientationLayoutElement : OrientationAdapter
    {
        [SerializeField] private Profile _landscape = new Profile();
        [SerializeField] private Profile _portrait = new Profile();

        public override void Apply(LayoutOrientation orientation)
        {
            var element = GetComponent<LayoutElement>();
            var profile = GetProfile(orientation);

            element.minWidth = profile.MinSize.x;
            element.minHeight = profile.MinSize.y;
            element.preferredWidth = profile.PreferredSize.x;
            element.preferredHeight = profile.PreferredSize.y;
            element.flexibleWidth = profile.FlexibleSize.x;
            element.flexibleHeight = profile.FlexibleSize.y;
            element.ignoreLayout = profile.IsIgnored;
        }

        public override void Capture(LayoutOrientation orientation)
        {
            var element = GetComponent<LayoutElement>();
            var profile = GetProfile(orientation);

            profile.MinSize = new Vector2(element.minWidth, element.minHeight);
            profile.PreferredSize = new Vector2(element.preferredWidth, element.preferredHeight);
            profile.FlexibleSize = new Vector2(element.flexibleWidth, element.flexibleHeight);
            profile.IsIgnored = element.ignoreLayout;
        }

        private Profile GetProfile(LayoutOrientation orientation)
        {
            return orientation == LayoutOrientation.Portrait ? _portrait : _landscape;
        }

        [Serializable]
        private class Profile
        {
            public Vector2 MinSize;
            public Vector2 PreferredSize;
            public Vector2 FlexibleSize;
            public bool IsIgnored;
        }
    }
}
