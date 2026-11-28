using System;
using System.Collections.Generic;
using Features.Skins.Data;
using UnityEngine;

namespace Features.Inventory.Data
{
    public class SkinPickerModel
    {
        public event Action Changed;

        public SkinPickerSortField SortField { get; private set; } = SkinPickerSortField.Rarity;
        public bool IsDescending { get; private set; } = true;
        public IReadOnlyCollection<Rarity> RarityFilter => _rarityFilter;
        public bool IsStatTrakOnly { get; private set; }
        public bool IsSouvenirOnly { get; private set; }
        public int PageSize { get; private set; } = 1;
        public int PageIndex { get; private set; }
        public int PagesCount { get; private set; } = 1;
        public int TotalCount => _entries.Count;
        public IReadOnlyList<SkinPickerEntry> Filtered => _filtered;
        public IReadOnlyList<SkinPickerEntry> CurrentPage => _currentPage;

        private readonly HashSet<Rarity> _rarityFilter = new HashSet<Rarity>();
        private readonly List<SkinPickerEntry> _entries = new List<SkinPickerEntry>();
        private readonly List<SkinPickerEntry> _filtered = new List<SkinPickerEntry>();
        private readonly List<SkinPickerEntry> _currentPage = new List<SkinPickerEntry>();

        private bool _isAutoRarity;
        private int _anchorIndex;

        public void SetEntries(IReadOnlyList<SkinPickerEntry> entries)
        {
            _entries.Clear();
            _entries.AddRange(entries);

            Rebuild(PageIndex);
        }

        public void SetSort(SkinPickerSortField field, bool isDescending)
        {
            SortField = field;
            IsDescending = isDescending;

            Rebuild(0);
        }

        public void ToggleRarity(Rarity rarity)
        {
            _isAutoRarity = false;

            var isRemoved = _rarityFilter.Remove(rarity);

            if (isRemoved == false)
            {
                _rarityFilter.Add(rarity);
            }

            Rebuild(0);
        }

        public void ClearRarityFilter()
        {
            _isAutoRarity = false;
            _rarityFilter.Clear();

            Rebuild(0);
        }

        public void SetStatTrakOnly(bool value)
        {
            IsStatTrakOnly = value;

            Rebuild(0);
        }

        public void SetSouvenirOnly(bool value)
        {
            IsSouvenirOnly = value;

            Rebuild(0);
        }

        public void SetPageSize(int size)
        {
            PageSize = Mathf.Max(1, size);

            Rebuild(_anchorIndex / PageSize);
        }

        public void NextPage()
        {
            Rebuild(PageIndex + 1);
        }

        public void PreviousPage()
        {
            Rebuild(PageIndex - 1);
        }

        public void ApplyAutoRarity(Rarity rarity)
        {
            var isAlreadyApplied = _isAutoRarity == true && _rarityFilter.Count == 1 && _rarityFilter.Contains(rarity) == true;

            if (isAlreadyApplied == true)
            {
                return;
            }

            _rarityFilter.Clear();
            _rarityFilter.Add(rarity);
            _isAutoRarity = true;

            Rebuild(0);
        }

        public void ReleaseAutoRarity()
        {
            if (_isAutoRarity == false)
            {
                return;
            }

            _isAutoRarity = false;
            _rarityFilter.Clear();

            Rebuild(0);
        }

        private void Rebuild(int pageIndex)
        {
            _filtered.Clear();

            foreach (var entry in _entries)
            {
                if (IsPassingFilter(entry) == true)
                {
                    _filtered.Add(entry);
                }
            }

            _filtered.Sort(Compare);

            PagesCount = Mathf.Max(1, Mathf.CeilToInt(_filtered.Count / (float)PageSize));
            PageIndex = Mathf.Clamp(pageIndex, 0, PagesCount - 1);

            _currentPage.Clear();

            var start = PageIndex * PageSize;
            var end = Mathf.Min(start + PageSize, _filtered.Count);

            for (var index = start; index < end; index++)
            {
                _currentPage.Add(_filtered[index]);
            }

            if (_anchorIndex / PageSize != PageIndex)
            {
                _anchorIndex = start;
            }

            Changed?.Invoke();
        }

        private bool IsPassingFilter(SkinPickerEntry entry)
        {
            if (_rarityFilter.Count > 0 && _rarityFilter.Contains(entry.Rarity) == false)
            {
                return false;
            }

            if (IsStatTrakOnly == true && entry.Skin.IsStatTrak == false)
            {
                return false;
            }

            if (IsSouvenirOnly == true && entry.Skin.IsSouvenir == false)
            {
                return false;
            }

            return true;
        }

        private int Compare(SkinPickerEntry left, SkinPickerEntry right)
        {
            var rarityResult = left.Rarity.CompareTo(right.Rarity);
            var priceResult = left.Price.CompareTo(right.Price);

            var result = SortField == SkinPickerSortField.Rarity ? rarityResult : priceResult;

            if (result == 0)
            {
                result = SortField == SkinPickerSortField.Rarity ? priceResult : rarityResult;
            }

            if (IsDescending == true)
            {
                result = -result;
            }

            if (result == 0)
            {
                result = string.CompareOrdinal(left.Skin.Id.Value, right.Skin.Id.Value);
            }

            return result;
        }
    }
}
