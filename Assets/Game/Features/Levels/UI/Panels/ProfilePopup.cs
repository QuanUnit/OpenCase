using System;
using System.Collections.Generic;
using Features.Levels.Data;
using Features.Levels.UI.Views;
using QCore.UISystem.Panels;
using Shared.Tools.Colors;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Levels.UI.Panels
{
    public class ProfilePopup : Panel
    {
        public event Action SettingsClicked;
        public event Action CloseClicked;

        public IReadOnlyList<LevelPathItemView> PathItems => _pathItems;

        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _closeButton;

        [Header("Level")]
        [SerializeField] private LevelBadgeGraphic _badge;
        [SerializeField] private Image _halo;
        [SerializeField, Range(0f, 1f)] private float _haloAlpha = 0.42f;
        [SerializeField] private TMP_Text _level;
        [SerializeField] private string _levelFormat = "LEVEL {0}";
        [SerializeField] private RectTransform _progress;
        [SerializeField] private TMP_Text _experience;
        [SerializeField] private string _experienceFormat = "{0} / {1} XP";

        [Header("Upcoming rewards")]
        [SerializeField] private ScrollRect _pathScroll;
        [SerializeField] private List<LevelPathItemView> _pathItems = new List<LevelPathItemView>();

        private void OnEnable()
        {
            _settingsButton.onClick.AddListener(SettingsClickHandle);
            _closeButton.onClick.AddListener(CloseClickHandle);

            _pathScroll.verticalNormalizedPosition = 1f;
        }

        public void SetLevel(int level, Color background)
        {
            _badge.SetLevel(level);
            _halo.color = background.WithAlpha(_haloAlpha);
            _level.text = string.Format(_levelFormat, level);
        }

        public void SetExperience(long current, long size)
        {
            _progress.anchorMax = new Vector2((float)current / size, 1f);
            _experience.text = string.Format(_experienceFormat, ExperienceFormatter.FormatAmount(current), ExperienceFormatter.FormatAmount(size));
        }

        private void SettingsClickHandle()
        {
            SettingsClicked?.Invoke();
        }

        private void CloseClickHandle()
        {
            CloseClicked?.Invoke();
        }

        private void OnDisable()
        {
            _settingsButton.onClick.RemoveListener(SettingsClickHandle);
            _closeButton.onClick.RemoveListener(CloseClickHandle);
        }
    }
}
