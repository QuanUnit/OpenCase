using System;
using System.Collections.Generic;
using Features.Cases.Configs;
using Features.Cases.Data;
using Shared.ContentLoading;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Cases.UI.Panels
{
    public class FreeCasesBlock : MonoBehaviour
    {
        public event Action<CaseId> OpenClicked;

        [SerializeField] private FreeCaseView _viewPrefab;
        [SerializeField] private RectTransform _content;
        [SerializeField] private ContentSizeFitter _contentFitter;

        private readonly List<FreeCaseView> _views = new List<FreeCaseView>();

        public void SetItems(IReadOnlyList<FreeCaseOpenings> items, Func<CaseId, CaseConfig> getCase, Func<CaseConfig, ContentImageSource> iconSourceFactory)
        {
            gameObject.SetActive(items.Count > 0);

            while (_views.Count < items.Count)
            {
                _views.Add(CreateView());
            }

            for (var index = 0; index < _views.Count; index++)
            {
                var view = _views[index];
                var isActive = index < items.Count;

                view.gameObject.SetActive(isActive);

                if (isActive == true)
                {
                    var caseConfig = getCase(items[index].CaseId);

                    view.SetData(caseConfig, items[index].Count, iconSourceFactory(caseConfig));
                }
            }

            FitContent(items.Count);
        }

        private FreeCaseView CreateView()
        {
            var view = Instantiate(_viewPrefab, _content);
            view.OpenClicked += ViewOpenClickHandle;

            return view;
        }

        private void FitContent(int itemsCount)
        {
            var isScrollable = itemsCount > 1;

            _contentFitter.enabled = isScrollable;

            if (isScrollable == false)
            {
                _content.sizeDelta = new Vector2(0f, _content.sizeDelta.y);
                _content.anchoredPosition = Vector2.zero;
            }
        }

        private void ViewOpenClickHandle(FreeCaseView sender)
        {
            OpenClicked?.Invoke(sender.CaseId);
        }

        private void OnDestroy()
        {
            foreach (var view in _views)
            {
                view.OpenClicked -= ViewOpenClickHandle;
            }
        }
    }
}
