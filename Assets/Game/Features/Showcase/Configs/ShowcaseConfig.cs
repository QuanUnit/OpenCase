using System.Collections.Generic;
using System.Linq;
using Features.Showcase.Data;
using Shared.Economy;
using UnityEngine;

namespace Features.Showcase.Configs
{
    [CreateAssetMenu(menuName = "Configs/Showcase/" + nameof(ShowcaseConfig), fileName = nameof(ShowcaseConfig))]
    public class ShowcaseConfig : ScriptableObject
    {
        public float IncomeFactor => _incomeFactor;
        public float IncomePriceExponent => _incomePriceExponent;
        public int StartSlotsCount => _startSlotsCount;
        public IReadOnlyList<Money> SlotPrices => _slotPrices.Select(MoneyMath.FromUnits).ToList();
        public IReadOnlyList<ShowcaseBankLevel> BankLevels => _bankLevels;
        public float FactoryNewMultiplier => _factoryNewMultiplier;
        public float FinishMultiplier => _finishMultiplier;
        public float RareSpecialMultiplier => _rareSpecialMultiplier;
        public float AccrualIntervalSeconds => _accrualIntervalSeconds;
        public float BankBadgeShare => _bankBadgeShare;
        public string PickerIncomeFormat => _pickerIncomeFormat;

        [Header("Income")]
        [SerializeField, Min(0f)] private float _incomeFactor = 0.06f;
        [SerializeField, Range(0f, 1f)] private float _incomePriceExponent = 0.7f;
        [SerializeField, Min(0.1f)] private float _accrualIntervalSeconds = 1f;

        [Header("Slots")]
        [SerializeField, Min(0)] private int _startSlotsCount = 2;
        [SerializeField] private List<float> _slotPrices = new List<float>();

        [Header("Bank")]
        [SerializeField] private List<ShowcaseBankLevel> _bankLevels = new List<ShowcaseBankLevel>();

        [Header("Skin multipliers")]
        [SerializeField, Min(0f)] private float _factoryNewMultiplier = 1.25f;
        [SerializeField, Min(0f)] private float _finishMultiplier = 1.25f;
        [SerializeField, Min(0f)] private float _rareSpecialMultiplier = 1.5f;

        [Header("UI")]
        [SerializeField, Range(0f, 1f)] private float _bankBadgeShare = 0.5f;
        [SerializeField] private string _pickerIncomeFormat = "+{0} / h";
    }
}
