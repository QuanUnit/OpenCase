using System.Collections.Generic;
using DG.Tweening;
using Shared.ContentLoading;
using Shared.Tools.Colors;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Contracts.UI.Panels
{
    public class ContractOutcomeTeaser : MonoBehaviour
    {
        [SerializeField] private Graphic _frame;
        [SerializeField] private Graphic _strip;
        [SerializeField] private Graphic _innerLight;
        [SerializeField, Range(0f, 1f)] private float _innerLightAlpha = 0.22f;
        [SerializeField] private Graphic _floor;
        [SerializeField, Range(0f, 1f)] private float _floorAlpha = 0.55f;
        [SerializeField] private Graphic _cardOutline;
        [SerializeField, Range(0f, 1f)] private float _cardOutlineAlpha = 0.35f;
        [SerializeField] private AsyncImage[] _silhouettes;
        [SerializeField] private CanvasGroup[] _silhouetteGroups;
        [SerializeField] private float _interval = 1.2f;
        [SerializeField] private float _fadeDuration = 0.35f;

        private readonly List<ContentImageSource> _sources = new List<ContentImageSource>();
        private int _sourceIndex;
        private int _shownSilhouette;
        private float _elapsed;
        private Sequence _fade;

        public void SetView(Color rarityColor, IReadOnlyList<ContentImageSource> sources)
        {
            _frame.color = rarityColor;
            _strip.color = rarityColor;
            _innerLight.color = rarityColor.WithAlpha(_innerLightAlpha);
            _floor.color = rarityColor.WithAlpha(_floorAlpha);
            _cardOutline.color = rarityColor.WithAlpha(_cardOutlineAlpha);

            _sources.Clear();
            _sources.AddRange(sources);

            Restart();
        }

        public void Clear()
        {
            _fade?.Kill();
            _sources.Clear();

            for (var index = 0; index < _silhouettes.Length; index++)
            {
                _silhouettes[index].Clear();
                _silhouetteGroups[index].alpha = 0f;
            }
        }

        private void OnEnable()
        {
            Restart();
        }

        private void OnDisable()
        {
            _fade?.Kill();
        }

        private void Update()
        {
            if (_sources.Count < 2)
            {
                return;
            }

            _elapsed += Time.unscaledDeltaTime;

            if (_elapsed < _interval)
            {
                return;
            }

            _elapsed = 0f;
            ShowNext();
        }

        private void Restart()
        {
            _fade?.Kill();
            _elapsed = 0f;
            _sourceIndex = 0;
            _shownSilhouette = 0;

            for (var index = 0; index < _silhouettes.Length; index++)
            {
                _silhouetteGroups[index].alpha = 0f;
            }

            if (_sources.Count == 0)
            {
                return;
            }

            _silhouettes[_shownSilhouette].Bind(_sources[_sourceIndex]);
            _silhouetteGroups[_shownSilhouette].alpha = 1f;

            PreloadNext();
        }

        private void ShowNext()
        {
            var hidden = 1 - _shownSilhouette;

            _fade?.Kill();
            _fade = DOTween.Sequence()
                .Join(Fade(_silhouetteGroups[_shownSilhouette], 0f))
                .Join(Fade(_silhouetteGroups[hidden], 1f))
                .SetUpdate(true)
                .SetLink(gameObject)
                .OnComplete(PreloadNext);

            _shownSilhouette = hidden;
            _sourceIndex = (_sourceIndex + 1) % _sources.Count;
        }

        private Tween Fade(CanvasGroup group, float alpha)
        {
            return DOTween.To(() => group.alpha, value => group.alpha = value, alpha, _fadeDuration);
        }

        private void PreloadNext()
        {
            if (_sources.Count < 2)
            {
                _silhouettes[1 - _shownSilhouette].Clear();
                return;
            }

            var nextIndex = (_sourceIndex + 1) % _sources.Count;

            _silhouettes[1 - _shownSilhouette].Bind(_sources[nextIndex]);
        }
    }
}
