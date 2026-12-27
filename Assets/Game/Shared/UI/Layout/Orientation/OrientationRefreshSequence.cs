using System;
using System.Collections.Generic;
using UnityEngine;

namespace Shared.UI.Layout.Orientation
{
    public static class OrientationRefreshSequence
    {
        public static void Run(IReadOnlyList<IOrientationRefreshable> refreshables, LayoutOrientation orientation, bool isOrientationChanged, Action rebuildLayouts)
        {
            foreach (var refreshable in refreshables)
            {
                var isSafeArea = refreshable is ISafeAreaRefreshable;

                if (isSafeArea == true && IsEnabled(refreshable) == true)
                {
                    refreshable.RefreshLayout(orientation, isOrientationChanged);
                }
            }

            rebuildLayouts.Invoke();

            foreach (var refreshable in refreshables)
            {
                var isSafeArea = refreshable is ISafeAreaRefreshable;

                if (isSafeArea == false && IsEnabled(refreshable) == true)
                {
                    refreshable.RefreshLayout(orientation, isOrientationChanged);
                }
            }
        }

        private static bool IsEnabled(IOrientationRefreshable refreshable)
        {
            var behaviour = refreshable as Behaviour;

            if (ReferenceEquals(behaviour, null) == true)
            {
                return true;
            }

            return behaviour.isActiveAndEnabled == true;
        }
    }
}
