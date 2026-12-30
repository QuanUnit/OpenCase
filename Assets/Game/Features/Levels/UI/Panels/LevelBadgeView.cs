using DG.Tweening;
using Features.Levels.Data;
using Features.Levels.UI.Views;
using Shared.UI.Effects;
using Shared.UI.Theme;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Levels.UI.Panels
{
    public class LevelBadgeView : MonoBehaviour
    {
        [SerializeField] private LevelBadgeGraphic _badge;
        [SerializeField] private ScalePunch _badgePunch;
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private Image _progress;

        [Header("Experience gain")]
        [SerializeField] private CanvasGroup _gainGroup;
        [SerializeField] private TMP_Text _gainText;
        [SerializeField] private string _gainFormat = "+{0} XP";
        [SerializeField, Min(0f)] private float _gainHoldDuration = 1.2f;

        [SerializeField] private UiTheme _theme;

        private int _level;
        private Sequence _progressSequence;
        private Sequence _gainSequence;

        public void SetLevel(int level)
        {
            _level = level;

            _badge.SetLevel(level);
            _levelText.text = level.ToString();
        }

        public void SetProgress(float normalized)
        {
            _progressSequence?.Kill();
            _progressSequence = null;
            _progress.fillAmount = normalized;
        }

        public void PlayProgress(int level, float normalized)
        {
            _progressSequence?.Kill();
            _progressSequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);

            if (level != _level)
            {
                _progressSequence.Append(CreateFill(_progress.fillAmount, 1f));
                _progressSequence.AppendCallback(() => ApplyNewLevel(level));
                _progressSequence.Append(CreateFill(0f, normalized));

                return;
            }

            _progressSequence.Append(CreateFill(_progress.fillAmount, normalized));
        }

        public void PlayGain(int amount)
        {
            _gainText.text = string.Format(_gainFormat, ExperienceFormatter.FormatAmount(amount));

            _gainSequence?.Kill();
            _gainSequence = DOTween.Sequence()
                .Append(DOVirtual.Float(0f, 1f, _theme.BaseDuration, ApplyGainAlpha))
                .AppendInterval(_gainHoldDuration)
                .Append(DOVirtual.Float(1f, 0f, _theme.BaseDuration, ApplyGainAlpha))
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        private void OnEnable()
        {
            ApplyGainAlpha(0f);
        }

        private void ApplyNewLevel(int level)
        {
            SetLevel(level);
            _badgePunch.Play();
        }

        private Tween CreateFill(float from, float to)
        {
            return DOVirtual.Float(from, to, _theme.CounterDuration, value => _progress.fillAmount = value).SetEase(Ease.OutQuad);
        }

        private void ApplyGainAlpha(float alpha)
        {
            _gainGroup.alpha = alpha;
        }

        private void OnDisable()
        {
            _progressSequence?.Complete(true);
            _progressSequence = null;
            _gainSequence?.Kill();
            _gainSequence = null;
        }
    }
}
