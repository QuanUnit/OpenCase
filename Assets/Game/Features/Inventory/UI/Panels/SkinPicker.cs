using System;
using System.Collections.Generic;
using Features.Inventory.Data;
using Features.Skins.Data;
using Shared.UI.Layout;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.UI.Panels
{
    public class SkinPicker : MonoBehaviour
    {
        public event Action<SkinInstanceId> SkinClicked;
        public event Action<SkinPickerSortField> SortFieldSelected;
        public event Action SortDirectionClicked;
        public event Action<Rarity> RarityClicked;
        public event Action ClearRarityClicked;
        public event Action StatTrakClicked;
        public event Action SouvenirClicked;
        public event Action ClearTypesClicked;
        public event Action PreviousClicked;
        public event Action NextClicked;
        public event Action<int> CapacityChanged;

        private const int AllOptionIndex = 0;
        private const int StatTrakOptionIndex = 1;
        private const int SouvenirOptionIndex = 2;

        public int Capacity => _gridCapacity.Capacity;

        [SerializeField] private GridPageCapacity _gridCapacity;
        [SerializeField] private Transform _cardsRoot;
        [SerializeField] private SkinView _cardPrefab;

        [Header("Sort")]
        [SerializeField] private SkinPickerDropdown _sortDropdown;
        [SerializeField] private SortOption[] _sortOptions;
        [SerializeField] private string _sortLabelFormat = "SORT: {0}";
        [SerializeField] private Button _sortDirectionButton;
        [SerializeField] private RectTransform _sortDirectionIcon;
        [SerializeField] private float _descendingAngle = 90f;
        [SerializeField] private float _ascendingAngle = -90f;

        [Header("Rarity")]
        [SerializeField] private SkinPickerDropdown _rarityDropdown;
        [SerializeField] private RarityOption[] _rarityOptions;
        [SerializeField] private string _allOptionLabel = "All";
        [SerializeField] private string _allRaritiesLabel = "ALL RARITIES";
        [SerializeField] private string _manyRaritiesFormat = "{0} RARITIES";

        [Header("Type")]
        [SerializeField] private SkinPickerDropdown _typeDropdown;
        [SerializeField] private string _statTrakOptionLabel = "StatTrak";
        [SerializeField] private string _souvenirOptionLabel = "Souvenir";
        [SerializeField] private string _allTypesLabel = "ALL TYPES";
        [SerializeField] private string _statTrakLabel = "STATTRAK";
        [SerializeField] private string _souvenirLabel = "SOUVENIR";
        [SerializeField] private string _bothTypesLabel = "ST + SOUVENIR";

        [Header("Paging")]
        [SerializeField] private Button _previousButton;
        [SerializeField] private Button _nextButton;
        [SerializeField] private TMP_Text _pageText;
        [SerializeField] private string _pageFormat = "{0} / {1}";
        [SerializeField] private TMP_Text _countText;
        [SerializeField] private string _countFormat = "{0} SKINS";

        [Header("Empty states")]
        [SerializeField] private GameObject _inventoryEmptyState;
        [SerializeField] private GameObject _nothingFoundState;

        private readonly List<SkinView> _cards = new List<SkinView>();
        private readonly Dictionary<SkinView, SkinInstanceId> _cardIds = new Dictionary<SkinView, SkinInstanceId>();
        private readonly List<SkinPickerDropdownOption.Data> _optionsBuffer = new List<SkinPickerDropdownOption.Data>();

        private void OnEnable()
        {
            _gridCapacity.CapacityChanged += CapacityChangeHandle;
            _sortDropdown.OptionClicked += SortOptionClickHandle;
            _rarityDropdown.OptionClicked += RarityOptionClickHandle;
            _typeDropdown.OptionClicked += TypeOptionClickHandle;
            _sortDirectionButton.onClick.AddListener(SortDirectionClickHandle);
            _previousButton.onClick.AddListener(PreviousClickHandle);
            _nextButton.onClick.AddListener(NextClickHandle);
        }

        public void SetCards(IReadOnlyList<SkinInstanceId> ids, IReadOnlyList<SkinView.Data> data, IReadOnlyList<SkinCardState> states)
        {
            while (_cards.Count < ids.Count)
            {
                var created = Instantiate(_cardPrefab, _cardsRoot);
                created.Clicked += CardClickHandle;
                _cards.Add(created);
            }

            _cardIds.Clear();

            for (var index = 0; index < _cards.Count; index++)
            {
                var card = _cards[index];
                var isUsed = index < ids.Count;

                card.gameObject.SetActive(isUsed);

                if (isUsed == false)
                {
                    continue;
                }

                card.SetView(data[index]);
                card.SetState(states[index]);
                _cardIds.Add(card, ids[index]);
            }
        }

        public void SetToolbar(SkinPickerSortField sortField, bool isDescending, IReadOnlyCollection<Rarity> rarities, bool isStatTrakOnly, bool isSouvenirOnly)
        {
            SetSortView(sortField, isDescending);
            SetRarityView(rarities);
            SetTypeView(isStatTrakOnly, isSouvenirOnly);
        }

        private void SetSortView(SkinPickerSortField sortField, bool isDescending)
        {
            _optionsBuffer.Clear();

            foreach (var option in _sortOptions)
            {
                var isChecked = option.Field == sortField;

                _optionsBuffer.Add(new SkinPickerDropdownOption.Data()
                {
                    Label = option.Label,
                    IsChecked = isChecked,
                });

                if (isChecked == true)
                {
                    _sortDropdown.SetLabel(string.Format(_sortLabelFormat, option.ButtonLabel));
                }
            }

            _sortDropdown.SetOptions(_optionsBuffer);
            _sortDirectionIcon.localEulerAngles = new Vector3(0f, 0f, isDescending == true ? _descendingAngle : _ascendingAngle);
        }

        private void SetRarityView(IReadOnlyCollection<Rarity> rarities)
        {
            _optionsBuffer.Clear();
            _optionsBuffer.Add(new SkinPickerDropdownOption.Data()
            {
                Label = _allOptionLabel,
                IsChecked = rarities.Count == 0,
            });

            var selectedLabel = _allRaritiesLabel;

            foreach (var option in _rarityOptions)
            {
                var isChecked = false;

                foreach (var rarity in rarities)
                {
                    if (rarity == option.Rarity)
                    {
                        isChecked = true;
                    }
                }

                if (isChecked == true)
                {
                    selectedLabel = option.ButtonLabel;
                }

                _optionsBuffer.Add(new SkinPickerDropdownOption.Data()
                {
                    Label = option.Label,
                    HasDot = true,
                    DotColor = option.Color,
                    IsChecked = isChecked,
                });
            }

            if (rarities.Count > 1)
            {
                selectedLabel = string.Format(_manyRaritiesFormat, rarities.Count);
            }

            _rarityDropdown.SetLabel(selectedLabel);
            _rarityDropdown.SetOptions(_optionsBuffer);
        }

        private void SetTypeView(bool isStatTrakOnly, bool isSouvenirOnly)
        {
            _optionsBuffer.Clear();
            _optionsBuffer.Add(new SkinPickerDropdownOption.Data()
            {
                Label = _allOptionLabel,
                IsChecked = isStatTrakOnly == false && isSouvenirOnly == false,
            });
            _optionsBuffer.Add(new SkinPickerDropdownOption.Data()
            {
                Label = _statTrakOptionLabel,
                IsChecked = isStatTrakOnly,
            });
            _optionsBuffer.Add(new SkinPickerDropdownOption.Data()
            {
                Label = _souvenirOptionLabel,
                IsChecked = isSouvenirOnly,
            });

            var label = _allTypesLabel;

            if (isStatTrakOnly == true && isSouvenirOnly == true)
            {
                label = _bothTypesLabel;
            }
            else if (isStatTrakOnly == true)
            {
                label = _statTrakLabel;
            }
            else if (isSouvenirOnly == true)
            {
                label = _souvenirLabel;
            }

            _typeDropdown.SetLabel(label);
            _typeDropdown.SetOptions(_optionsBuffer);
        }

        public void SetPaging(int pageIndex, int pagesCount, int filteredCount)
        {
            var hasPages = pagesCount > 1;

            _previousButton.gameObject.SetActive(hasPages);
            _nextButton.gameObject.SetActive(hasPages);
            _pageText.gameObject.SetActive(hasPages);
            _pageText.SetText(_pageFormat, pageIndex + 1, pagesCount);
            _countText.SetText(_countFormat, filteredCount);
            _previousButton.interactable = pageIndex > 0;
            _nextButton.interactable = pageIndex < pagesCount - 1;
        }

        public void SetEmptyStates(bool isInventoryEmpty, bool isNothingFound)
        {
            _inventoryEmptyState.SetActive(isInventoryEmpty);
            _nothingFoundState.SetActive(isNothingFound);
        }

        private void CardClickHandle(SkinView sender)
        {
            SkinClicked?.Invoke(_cardIds[sender]);
        }

        private void CapacityChangeHandle(int capacity)
        {
            CapacityChanged?.Invoke(capacity);
        }

        private void SortOptionClickHandle(int index)
        {
            SortFieldSelected?.Invoke(_sortOptions[index].Field);
        }

        private void SortDirectionClickHandle()
        {
            SortDirectionClicked?.Invoke();
        }

        private void RarityOptionClickHandle(int index)
        {
            if (index == AllOptionIndex)
            {
                ClearRarityClicked?.Invoke();
                return;
            }

            RarityClicked?.Invoke(_rarityOptions[index - 1].Rarity);
        }

        private void TypeOptionClickHandle(int index)
        {
            if (index == StatTrakOptionIndex)
            {
                StatTrakClicked?.Invoke();
            }
            else if (index == SouvenirOptionIndex)
            {
                SouvenirClicked?.Invoke();
            }
            else
            {
                ClearTypesClicked?.Invoke();
            }
        }

        private void PreviousClickHandle()
        {
            PreviousClicked?.Invoke();
        }

        private void NextClickHandle()
        {
            NextClicked?.Invoke();
        }

        private void OnDisable()
        {
            _gridCapacity.CapacityChanged -= CapacityChangeHandle;
            _sortDropdown.OptionClicked -= SortOptionClickHandle;
            _rarityDropdown.OptionClicked -= RarityOptionClickHandle;
            _typeDropdown.OptionClicked -= TypeOptionClickHandle;
            _sortDirectionButton.onClick.RemoveListener(SortDirectionClickHandle);
            _previousButton.onClick.RemoveListener(PreviousClickHandle);
            _nextButton.onClick.RemoveListener(NextClickHandle);
        }

        [Serializable]
        public struct SortOption
        {
            public SkinPickerSortField Field;
            public string Label;
            public string ButtonLabel;
        }

        [Serializable]
        public struct RarityOption
        {
            public Rarity Rarity;
            public string Label;
            public string ButtonLabel;
            public Color Color;
        }
    }
}
