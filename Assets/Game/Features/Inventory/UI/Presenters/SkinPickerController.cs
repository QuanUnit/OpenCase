using System;
using System.Collections.Generic;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Inventory.UI.Panels;
using Features.Skins.Data;

namespace Features.Inventory.UI.Presenters
{
    public class SkinPickerController
    {
        public event Action<Skin> SkinClicked;

        public SkinPickerModel Model { get; }

        private readonly SkinPicker _view;
        private readonly ISkinCardDataFactory _cardDataFactory;
        private readonly Dictionary<SkinInstanceId, SkinPickerEntry> _entriesCache = new Dictionary<SkinInstanceId, SkinPickerEntry>();
        private readonly List<SkinPickerEntry> _entries = new List<SkinPickerEntry>();
        private readonly List<SkinInstanceId> _pageIds = new List<SkinInstanceId>();
        private readonly List<SkinCardData> _pageData = new List<SkinCardData>();
        private readonly List<SkinCardState> _pageStates = new List<SkinCardState>();

        private Func<Skin, SkinCardState> _stateGetter;
        private Func<Skin, SkinCardData> _cardDataGetter;
        private Func<Skin, SkinPickerEntry> _entryGetter;

        public SkinPickerController(SkinPicker view, ISkinCardDataFactory cardDataFactory)
        {
            _view = view;
            _cardDataFactory = cardDataFactory;

            Model = new SkinPickerModel();
            _cardDataGetter = _cardDataFactory.Create;
            _entryGetter = _cardDataFactory.CreateEntry;
        }

        public void SetEntryGetter(Func<Skin, SkinPickerEntry> entryGetter)
        {
            _entryGetter = entryGetter;
            _entriesCache.Clear();
        }

        public void SetCardDataGetter(Func<Skin, SkinCardData> cardDataGetter)
        {
            _cardDataGetter = cardDataGetter;
        }

        public void Start(Func<Skin, SkinCardState> stateGetter)
        {
            _stateGetter = stateGetter;

            _view.SkinClicked += SkinClickHandle;
            _view.SortFieldSelected += SortFieldSelectHandle;
            _view.SortDirectionClicked += SortDirectionClickHandle;
            _view.ClearTypesClicked += ClearTypesClickHandle;
            _view.RarityClicked += RarityClickHandle;
            _view.ClearRarityClicked += ClearRarityClickHandle;
            _view.StatTrakClicked += StatTrakClickHandle;
            _view.SouvenirClicked += SouvenirClickHandle;
            _view.PreviousClicked += PreviousClickHandle;
            _view.NextClicked += NextClickHandle;
            _view.CapacityChanged += CapacityChangeHandle;
            Model.Changed += ModelChangeHandle;

            Model.SetPageSize(_view.Capacity);
        }

        public void SetSkins(IEnumerable<Skin> skins)
        {
            _entries.Clear();

            foreach (var skin in skins)
            {
                var isCached = _entriesCache.TryGetValue(skin.Id, out var entry);

                if (isCached == false)
                {
                    entry = _entryGetter.Invoke(skin);
                    _entriesCache.Add(skin.Id, entry);
                }

                _entries.Add(entry);
            }

            Model.SetEntries(_entries);
        }

        public void RefreshStates()
        {
            Render();
        }

        public void CloseDropdowns()
        {
            _view.CloseDropdowns();
        }

        public void Stop()
        {
            _view.SkinClicked -= SkinClickHandle;
            _view.SortFieldSelected -= SortFieldSelectHandle;
            _view.SortDirectionClicked -= SortDirectionClickHandle;
            _view.ClearTypesClicked -= ClearTypesClickHandle;
            _view.RarityClicked -= RarityClickHandle;
            _view.ClearRarityClicked -= ClearRarityClickHandle;
            _view.StatTrakClicked -= StatTrakClickHandle;
            _view.SouvenirClicked -= SouvenirClickHandle;
            _view.PreviousClicked -= PreviousClickHandle;
            _view.NextClicked -= NextClickHandle;
            _view.CapacityChanged -= CapacityChangeHandle;
            Model.Changed -= ModelChangeHandle;
        }

        private void ModelChangeHandle()
        {
            Render();
        }

        private void Render()
        {
            _pageIds.Clear();
            _pageData.Clear();
            _pageStates.Clear();

            foreach (var entry in Model.CurrentPage)
            {
                _pageIds.Add(entry.Skin.Id);
                _pageData.Add(_cardDataGetter.Invoke(entry.Skin));
                _pageStates.Add(_stateGetter.Invoke(entry.Skin));
            }

            var isInventoryEmpty = Model.TotalCount == 0;
            var isNothingFound = isInventoryEmpty == false && Model.Filtered.Count == 0;

            _view.SetCards(_pageIds, _pageData, _pageStates);
            _view.SetToolbar(Model.SortField, Model.IsDescending, Model.RarityFilter, Model.IsStatTrakOnly, Model.IsSouvenirOnly);
            _view.SetPaging(Model.PageIndex, Model.PagesCount, Model.Filtered.Count);
            _view.SetEmptyStates(isInventoryEmpty, isNothingFound);
        }

        private void SkinClickHandle(SkinInstanceId skinId)
        {
            foreach (var entry in Model.CurrentPage)
            {
                if (entry.Skin.Id == skinId)
                {
                    SkinClicked?.Invoke(entry.Skin);
                    return;
                }
            }
        }

        private void SortFieldSelectHandle(SkinPickerSortField field)
        {
            Model.SetSort(field, Model.IsDescending);
        }

        private void SortDirectionClickHandle()
        {
            Model.SetSort(Model.SortField, Model.IsDescending == false);
        }

        private void ClearTypesClickHandle()
        {
            Model.SetStatTrakOnly(false);
            Model.SetSouvenirOnly(false);
        }

        private void RarityClickHandle(Rarity rarity)
        {
            Model.ToggleRarity(rarity);
        }

        private void ClearRarityClickHandle()
        {
            Model.ClearRarityFilter();
        }

        private void StatTrakClickHandle()
        {
            Model.SetStatTrakOnly(Model.IsStatTrakOnly == false);
        }

        private void SouvenirClickHandle()
        {
            Model.SetSouvenirOnly(Model.IsSouvenirOnly == false);
        }

        private void PreviousClickHandle()
        {
            Model.PreviousPage();
        }

        private void NextClickHandle()
        {
            Model.NextPage();
        }

        private void CapacityChangeHandle(int capacity)
        {
            Model.SetPageSize(capacity);
        }
    }
}
