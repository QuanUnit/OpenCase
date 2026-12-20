using System;
using Shared.Economy;
using UnityEngine;

namespace Features.Showcase.Data
{
    [Serializable]
    public struct ShowcaseBankLevel
    {
        public Money Capacity => MoneyMath.FromUnits(_capacity);
        public Money UpgradeCost => MoneyMath.FromUnits(_upgradeCost);

        [SerializeField, Min(0f)] private float _capacity;
        [SerializeField, Min(0f)] private float _upgradeCost;
    }
}
