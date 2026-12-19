using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Shared.UI.Effects
{
    [DisallowMultipleComponent]
    public class ButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Selectable _selectable;
        [SerializeField] private Vector3 _restScale = Vector3.one;
        [SerializeField] private float _hoverScale = 1.03f;
        [SerializeField] private float _pressScale = 0.96f;
        [SerializeField] private float _duration = 0.12f;
        [SerializeField] private Ease _ease = Ease.OutQuad;

        [Header("Color")]
        [SerializeField] private bool _useColorLerp;
        [SerializeField] private Graphic _colorTarget;
        [SerializeField] private Color _normalColor = new Color32(0x13, 0x16, 0x1E, 0xFF);
        [SerializeField] private Color _hoverColor = new Color32(0x1B, 0x1F, 0x2A, 0xFF);

        [Header("Disabled")]
        [SerializeField] private CanvasGroup _disabledGroup;
        [SerializeField, Range(0f, 1f)] private float _disabledAlpha = 0.4f;
        [SerializeField] private ButtonDisabledTint[] _disabledTints = Array.Empty<ButtonDisabledTint>();

        private bool _isHovered;
        private bool _isPressed;
        private bool _wasInteractable = true;
        private bool _hasDefaultColors;
        private Color _defaultNormalColor;
        private Color _defaultHoverColor;
        private Tween _scaleTween;
        private Tween _colorTween;
        private Tween _alphaTween;
        private Color[] _enabledTintColors;
        private bool _isTintedDisabled;

        private void OnEnable()
        {
            _wasInteractable = IsInteractable();

            if (_disabledGroup != null)
            {
                _disabledGroup.alpha = _wasInteractable == true ? 1f : _disabledAlpha;
            }

            ApplyDisabledTints(_wasInteractable == false);
        }

        private void Update()
        {
            var isInteractable = IsInteractable();

            if (isInteractable == _wasInteractable)
            {
                return;
            }

            _wasInteractable = isInteractable;

            if (isInteractable == false)
            {
                _isHovered = false;
                _isPressed = false;
            }

            Refresh();
        }

        private void OnDisable()
        {
            _scaleTween?.Kill();
            _colorTween?.Kill();
            _alphaTween?.Kill();
            _scaleTween = null;
            _colorTween = null;
            _alphaTween = null;
            _isHovered = false;
            _isPressed = false;
            _target.localScale = _restScale;
            ApplyDisabledTints(false);

            if (_useColorLerp == true)
            {
                _colorTarget.color = _normalColor;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isHovered = true;
            Refresh();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;
            _isPressed = false;
            Refresh();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _isPressed = true;
            Refresh();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isPressed = false;
            Refresh();
        }

        public void SetColors(Color normal, Color hover)
        {
            EnsureDefaultColors();

            _normalColor = normal;
            _hoverColor = hover;

            ApplyColorImmediately();
        }

        public void RestoreColors()
        {
            EnsureDefaultColors();

            _normalColor = _defaultNormalColor;
            _hoverColor = _defaultHoverColor;

            ApplyColorImmediately();
        }

        private void EnsureDefaultColors()
        {
            if (_hasDefaultColors == true)
            {
                return;
            }

            _hasDefaultColors = true;
            _defaultNormalColor = _normalColor;
            _defaultHoverColor = _hoverColor;
        }

        private void ApplyColorImmediately()
        {
            if (_useColorLerp == false)
            {
                return;
            }

            _colorTween?.Kill();
            _colorTween = null;

            var isHighlighted = IsInteractable() == true && _isHovered == true;
            var color = isHighlighted == true ? _hoverColor : _normalColor;

            if (_isTintedDisabled == true && IsTinted(_colorTarget) == true)
            {
                _enabledTintColors[GetTintIndex(_colorTarget)] = color;

                return;
            }

            _colorTarget.color = color;
        }

        private void ApplyDisabledTints(bool isDisabled)
        {
            if (isDisabled == _isTintedDisabled)
            {
                return;
            }

            _isTintedDisabled = isDisabled;

            if (isDisabled == true)
            {
                _enabledTintColors = new Color[_disabledTints.Length];

                for (var i = 0; i < _disabledTints.Length; i++)
                {
                    _enabledTintColors[i] = _disabledTints[i].Graphic.color;
                    _disabledTints[i].Graphic.color = _disabledTints[i].Color;
                }

                return;
            }

            for (var i = 0; i < _disabledTints.Length; i++)
            {
                _disabledTints[i].Graphic.color = _enabledTintColors[i];
            }
        }

        private bool IsTinted(Graphic graphic)
        {
            return GetTintIndex(graphic) >= 0;
        }

        private int GetTintIndex(Graphic graphic)
        {
            for (var i = 0; i < _disabledTints.Length; i++)
            {
                if (_disabledTints[i].Graphic == graphic)
                {
                    return i;
                }
            }

            return -1;
        }

        private bool IsInteractable()
        {
            return _selectable == null || _selectable.IsInteractable() == true;
        }

        private void Refresh()
        {
            var isInteractable = IsInteractable();
            var scale = 1f;

            ApplyDisabledTints(isInteractable == false);

            if (isInteractable == true && _isPressed == true)
            {
                scale = _pressScale;
            }
            else if (isInteractable == true && _isHovered == true)
            {
                scale = _hoverScale;
            }

            _scaleTween?.Kill();
            _scaleTween = _target
                .DOScale(_restScale * scale, _duration)
                .SetEase(_ease)
                .SetUpdate(true)
                .SetLink(gameObject);

            if (_disabledGroup != null)
            {
                _alphaTween?.Kill();
                var targetAlpha = isInteractable == true ? 1f : _disabledAlpha;

                _alphaTween = DOTween
                    .To(() => _disabledGroup.alpha, value => _disabledGroup.alpha = value, targetAlpha, _duration)
                    .SetEase(_ease)
                    .SetUpdate(true)
                    .SetLink(gameObject);
            }

            if (_useColorLerp == true)
            {
                var color = isInteractable == true && _isHovered == true ? _hoverColor : _normalColor;

                _colorTween?.Kill();
                _colorTween = null;

                if (isInteractable == false && IsTinted(_colorTarget) == true)
                {
                    return;
                }

                _colorTween = DOTween
                    .To(() => _colorTarget.color, value => _colorTarget.color = value, color, _duration)
                    .SetEase(_ease)
                    .SetUpdate(true)
                    .SetLink(gameObject);
            }
        }

#if UNITY_EDITOR

        private void Reset()
        {
            _target = transform;
            _selectable = GetComponent<Selectable>();
            _colorTarget = GetComponent<Graphic>();
        }

#endif
    }
}
