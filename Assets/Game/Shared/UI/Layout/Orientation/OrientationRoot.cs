using System;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Layout.Orientation
{
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public class OrientationRoot : MonoBehaviour
    {
        public event Action<LayoutOrientation> Changed;

        public LayoutOrientation Current { get; private set; }

        [SerializeField] private CanvasScaler _canvasScaler;
        [SerializeField] private OrientationLayoutConfig _config;

        private readonly ScreenStateTracker _screenStateTracker = new ScreenStateTracker();

        private bool _isRefreshPending;
        private bool _isOrientationChanged;

        private void Awake()
        {
            CheckScreen();
        }

        private void OnEnable()
        {
            CheckScreen();
        }

        private void Update()
        {
            CheckScreen();
        }

        private void LateUpdate()
        {
            if (_isRefreshPending == false)
            {
                return;
            }

            var isOrientationChanged = _isOrientationChanged;
            _isRefreshPending = false;
            _isOrientationChanged = false;

            var refreshables = GetComponentsInChildren<IOrientationRefreshable>();
            OrientationRefreshSequence.Run(refreshables, Current, isOrientationChanged, Canvas.ForceUpdateCanvases);
        }

        private void CheckScreen()
        {
            var change = _screenStateTracker.Track(Screen.width, Screen.height, Screen.safeArea);

            if (change == ScreenChange.None)
            {
                return;
            }

            _isRefreshPending = true;

            if (change == ScreenChange.SafeArea)
            {
                return;
            }

            var orientation = LayoutOrientationMath.Resolve(Screen.width, Screen.height, _config.PortraitMaxAspect);
            _canvasScaler.referenceResolution = _config.GetReferenceResolution(orientation);

            if (orientation == Current)
            {
                return;
            }

            Current = orientation;
            _isOrientationChanged = true;
            Changed?.Invoke(Current);
        }
    }
}
