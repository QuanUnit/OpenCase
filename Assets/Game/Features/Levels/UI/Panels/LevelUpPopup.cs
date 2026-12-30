using System;
using System.Collections.Generic;
using DG.Tweening;
using Features.Levels.Data;
using Features.Levels.UI.Views;
using QCore.UISystem.Panels;
using Shared.ContentLoading;
using Shared.Tools.Colors;
using Shared.UI.Effects;
using Shared.UI.Layout.Orientation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Levels.UI.Panels
{
    public class LevelUpPopup : Panel, IOrientationRefreshable
    {
        public event Action OpenNowClicked;
        public event Action LaterClicked;

        [Header("Stage")]
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Button _skipButton;
        [SerializeField] private LayoutElement _badgeSlot;
        [SerializeField] private LevelBadgeGraphic _badge;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private LayoutElement _titleSlot;
        [SerializeField] private string _titleFormat = "LEVEL {0}";
        [SerializeField] private LayoutElement _buttonsGap;

        [Header("Light")]
        [SerializeField] private Image _glow;
        [SerializeField] private Image _rays;
        [SerializeField] private RotateLoop _raysRotation;
        [SerializeField] private ShockwaveRing _shockwave;
        [SerializeField] private Image _shockwaveImage;
        [SerializeField] private ScreenFlash _flash;

        [Header("Reward")]
        [SerializeField] private CanvasGroup _rewardGroup;
        [SerializeField] private LevelRewardView _reward;
        [SerializeField] private LevelRewardsRow _rewardsRow;

        [Header("Buttons")]
        [SerializeField] private CanvasGroup _buttonsGroup;
        [SerializeField] private Button _openNowButton;
        [SerializeField] private Button _laterButton;

        [Header("Looks")]
        [SerializeField] private LevelUpLook _ordinaryLook = new LevelUpLook();
        [SerializeField] private LevelUpLook _roundLook = new LevelUpLook();

        [Header("Timings")]
        [SerializeField, Min(0f)] private float _appearDuration = 0.26f;
        [SerializeField, Min(0f)] private float _holdDuration = 0.4f;
        [SerializeField, Min(0f)] private float _pageDuration = 0.13f;
        [SerializeField, Min(0f)] private float _mergeDuration = 0.8f;
        [SerializeField, Min(0f)] private float _lightDuration = 0.9f;
        [SerializeField, Min(0f)] private float _blockDuration = 0.32f;
        [SerializeField, Min(0f)] private float _buttonsDelay = 0.12f;

        private Sequence _sequence;
        private LevelUpLook _look;
        private int _level;
        private bool _isRound;
        private LayoutOrientation _orientation;

        private void OnEnable()
        {
            _skipButton.onClick.AddListener(SkipClickHandle);
            _openNowButton.onClick.AddListener(OpenNowClickHandle);
            _laterButton.onClick.AddListener(LaterClickHandle);

            _orientation = GetComponentInParent<OrientationRoot>(true).Current;
        }

        public void RefreshLayout(LayoutOrientation orientation, bool isOrientationChanged)
        {
            _orientation = orientation;

            if (_look != null)
            {
                ApplySizes();
            }
        }

        public void SetReward(string caseName, int openings, ContentImageSource icon)
        {
            _reward.gameObject.SetActive(true);
            _rewardsRow.gameObject.SetActive(false);
            _reward.SetView(caseName, openings, icon);
        }

        public void SetRewards(IReadOnlyList<ContentImageSource> icons, int openings)
        {
            _reward.gameObject.SetActive(false);
            _rewardsRow.gameObject.SetActive(true);
            _rewardsRow.SetView(icons, openings);
        }

        public void Play(int fromLevel, int toLevel, bool isRound, Color background)
        {
            _level = toLevel;
            _isRound = isRound;
            _look = isRound == true ? _roundLook : _ordinaryLook;
            _glow.color = background.WithAlpha(0f);
            _rays.color = background.WithAlpha(0f);
            _shockwaveImage.color = background.WithAlpha(0f);

            ApplySizes();
            ApplyLevel(fromLevel);
            ApplyBlocks(0f);
            _buttonsGroup.blocksRaycasts = false;
            ApplyScales(1f, 1f);
            _group.alpha = 0f;

            _sequence?.Kill();
            _sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
            _sequence.Append(DOVirtual.Float(0f, 1f, _appearDuration, value => _group.alpha = value));

            AppendPages(fromLevel, toLevel);
            AppendSwap();
            AppendBlocks();
        }

        private void AppendPages(int fromLevel, int toLevel)
        {
            for (var level = fromLevel + 1; level < toLevel; level++)
            {
                var pageLevel = level;

                _sequence.AppendCallback(() => ApplyLevel(pageLevel));
                _sequence.AppendInterval(_pageDuration);
            }

            if (_isRound == true)
            {
                _sequence.AppendCallback(PrepareMerge);
                _sequence.AppendInterval(_holdDuration - _appearDuration);
                _sequence.Append(DOVirtual.Float(0f, 1f, _mergeDuration, _badge.SetMerge));

                return;
            }

            if (toLevel - fromLevel == 1)
            {
                _sequence.AppendInterval(_holdDuration - _appearDuration);
            }
        }

        private void AppendSwap()
        {
            var ease = _isRound == true ? Ease.OutBack : Ease.OutQuad;

            _sequence.AppendCallback(SwapHandle);
            _sequence.Append(DOVirtual.Float(0f, 1f, _look.SettleDuration, ApplySettle).SetEase(ease));
            _sequence.Join(DOVirtual.Float(0f, 1f, _lightDuration, ApplyLight));
        }

        private void AppendBlocks()
        {
            var start = _sequence.Duration() - Mathf.Max(_look.SettleDuration, _lightDuration) + _look.RewardDelay;

            _sequence.Insert(start, DOVirtual.Float(0f, 1f, _blockDuration, value => _rewardGroup.alpha = value));
            _sequence.Insert(start + _buttonsDelay, DOVirtual.Float(0f, 1f, _blockDuration, value => _buttonsGroup.alpha = value));
            _sequence.InsertCallback(start + _buttonsDelay + _blockDuration, EnableButtons);
        }

        private void EnableButtons()
        {
            _buttonsGroup.blocksRaycasts = true;
        }

        private void PrepareMerge()
        {
            _badge.SetLevel(_level);
            _badge.SetMerge(0f);
        }

        private void SwapHandle()
        {
            ApplyLevel(_level);

            if (_isRound == false)
            {
                return;
            }

            _shockwave.Play();
            _flash.Play(_glow.color);
            _raysRotation.Play();
        }

        private void ApplySizes()
        {
            var sizes = _orientation == LayoutOrientation.Portrait ? _look.Portrait : _look.Landscape;

            _badgeSlot.preferredWidth = sizes.Badge;
            _badgeSlot.preferredHeight = sizes.Badge;
            _glow.rectTransform.sizeDelta = new Vector2(sizes.Glow, sizes.Glow);
            _title.fontSize = sizes.Title;
            _titleSlot.preferredHeight = sizes.Title;
            _buttonsGap.preferredHeight = sizes.ButtonsGap;
        }

        private void ApplyLevel(int level)
        {
            _badge.SetLevel(level);
            _title.text = string.Format(_titleFormat, level);
        }

        private void ApplySettle(float progress)
        {
            ApplyScales(Mathf.LerpUnclamped(_look.BadgeStartScale, 1f, progress), Mathf.LerpUnclamped(_look.TitleStartScale, 1f, progress));
        }

        private void ApplyScales(float badgeScale, float titleScale)
        {
            _badge.transform.localScale = Vector3.one * badgeScale;
            _title.transform.localScale = Vector3.one * titleScale;
        }

        private void ApplyLight(float progress)
        {
            _glow.color = _glow.color.WithAlpha(_look.GlowAlpha * progress);
            _rays.color = _rays.color.WithAlpha(_look.RaysAlpha * progress);
        }

        private void ApplyBlocks(float alpha)
        {
            _rewardGroup.alpha = alpha;
            _buttonsGroup.alpha = alpha;
        }

        private void SkipClickHandle()
        {
            if (_sequence == null || _sequence.IsActive() == false)
            {
                return;
            }

            KillSequence();
            ApplyLevel(_level);
            ApplyScales(1f, 1f);
            ApplyLight(1f);
            ApplyBlocks(1f);
            EnableButtons();
            _group.alpha = 1f;

            if (_isRound == true)
            {
                _raysRotation.Play();
            }
        }

        private void KillSequence()
        {
            _sequence?.Kill();
            _sequence = null;
        }

        private void OpenNowClickHandle()
        {
            OpenNowClicked?.Invoke();
        }

        private void LaterClickHandle()
        {
            LaterClicked?.Invoke();
        }

        private void OnDisable()
        {
            _skipButton.onClick.RemoveListener(SkipClickHandle);
            _openNowButton.onClick.RemoveListener(OpenNowClickHandle);
            _laterButton.onClick.RemoveListener(LaterClickHandle);

            KillSequence();
        }
    }
}
