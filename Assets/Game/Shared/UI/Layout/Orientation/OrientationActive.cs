using System;
using UnityEngine;

namespace Shared.UI.Layout.Orientation
{
    [DisallowMultipleComponent]
    public class OrientationActive : OrientationAdapter
    {
        [SerializeField] private GameObject[] _landscapeObjects = Array.Empty<GameObject>();
        [SerializeField] private GameObject[] _portraitObjects = Array.Empty<GameObject>();
        [SerializeField] private Behaviour[] _landscapeBehaviours = Array.Empty<Behaviour>();
        [SerializeField] private Behaviour[] _portraitBehaviours = Array.Empty<Behaviour>();

        public override void Apply(LayoutOrientation orientation)
        {
            var isPortrait = orientation == LayoutOrientation.Portrait;

            if (isPortrait == true)
            {
                SetState(_landscapeObjects, _landscapeBehaviours, false);
                SetState(_portraitObjects, _portraitBehaviours, true);

                return;
            }

            SetState(_portraitObjects, _portraitBehaviours, false);
            SetState(_landscapeObjects, _landscapeBehaviours, true);
        }

        public override void Capture(LayoutOrientation orientation)
        {
        }

        private void SetState(GameObject[] objects, Behaviour[] behaviours, bool isActive)
        {
            foreach (var target in objects)
            {
                target.SetActive(isActive);
            }

            foreach (var behaviour in behaviours)
            {
                behaviour.enabled = isActive;
            }
        }
    }
}
