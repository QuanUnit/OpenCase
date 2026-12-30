using System;
using System.Collections.Generic;
using System.Linq;
using QCore.Tools.Collections;
using Features.Cases.Data;
using QCore.UISystem.Panels;
using Features.Cases.Configs;
using Shared.ContentLoading;
using UnityEngine;

namespace Features.Cases.UI.Panels
{
    public class CasesSubPanel : Panel
    {
        public event Action<CaseId> CaseOpenClicked;
        public CaseSpinSubPanel CaseSpinSubPanel => _caseSpinSubPanel;
    
        [SerializeField] private CaseSpinSubPanel _caseSpinSubPanel;
        [SerializeField] private CasesCategoryTitle _casesCategoryTitlePrefab;
        [SerializeField] private CaseView _caseViewPrefab;
        [SerializeField] private GameObject _casesGridPrefab;

        [SerializeField] private Transform _viewport;
        [SerializeField] private FreeCasesBlock _freeCasesBlock;

        private readonly Dictionary<CaseId, CaseView> _createdCasesMap = new Dictionary<CaseId, CaseView>();
        private readonly List<CaseId> _builtCaseIds = new List<CaseId>();
        private readonly List<GameObject> _createdObjects = new List<GameObject>();

        private void OnEnable()
        {
            _freeCasesBlock.OpenClicked += RequestOpenCase;
        }

        public void SetFreeCases(IReadOnlyList<FreeCaseOpenings> items, Func<CaseId, CaseConfig> getCase, Func<CaseConfig, ContentImageSource> iconSourceFactory)
        {
            _freeCasesBlock.SetItems(items, getCase, iconSourceFactory);
        }

        public void RequestOpenCase(CaseId caseId)
        {
            CaseOpenClicked?.Invoke(caseId);
        }

        public void CreateCasesViews(IEnumerable<KeyValue<CasesCategory, List<CaseConfig>>> casesData, Func<CaseConfig, ContentImageSource> iconSourceFactory)
        {
            var caseIds = casesData.SelectMany(pair => pair.Value).Select(caseConfig => caseConfig.Id).ToList();

            if (_createdCasesMap.Count != 0 && caseIds.SequenceEqual(_builtCaseIds) == true)
            {
                return;
            }

            ClearCasesViews();
            _builtCaseIds.AddRange(caseIds);

            foreach (var pair in casesData)
            {
                var category = pair.Key;

                var title = CrateCategoryTitle(category, _viewport);
                var casesGrid = Instantiate(_casesGridPrefab, _viewport);

                _createdObjects.Add(title.gameObject);
                _createdObjects.Add(casesGrid);
                
                foreach (var caseConfig in pair.Value)
                {
                    var caseView = CreateCaseView(caseConfig, iconSourceFactory(caseConfig), casesGrid.transform);

                    caseView.OpenClicked += CaseOpenClickHandle;
                    _createdCasesMap.Add(caseConfig.Id, caseView);
                }
            }
        }

        private void CaseOpenClickHandle(CaseView sender)
        {
            RequestOpenCase(sender.CaseId);
        }

        private CaseView CreateCaseView(CaseConfig caseConfig, ContentImageSource iconSource, Transform parent)
        {
            var result = Instantiate(_caseViewPrefab, parent);
            result.SetData(caseConfig, iconSource);

            return result;
        }

        private CasesCategoryTitle CrateCategoryTitle(CasesCategory category, Transform parent)
        {
            var result = Instantiate(_casesCategoryTitlePrefab, parent);
            result.SetData(category.Name);

            return result;
        }

        public void ClearCasesViews()
        {
            if (_createdObjects.Count == 0) return;
            
            foreach (var caseView in _createdCasesMap.Values)
            {
                caseView.OpenClicked -= CaseOpenClickHandle;
            }
            
            foreach (var createdObject in _createdObjects)
            {
                Destroy(createdObject);
            }
            
            _createdObjects.Clear();
            _createdCasesMap.Clear();
            _builtCaseIds.Clear();
        }

        private void OnDisable()
        {
            _freeCasesBlock.OpenClicked -= RequestOpenCase;
        }

        private void OnDestroy()
        {
            foreach (var caseView in _createdCasesMap.Values)
            {
                caseView.OpenClicked -= CaseOpenClickHandle;
            }
        }
    }
}