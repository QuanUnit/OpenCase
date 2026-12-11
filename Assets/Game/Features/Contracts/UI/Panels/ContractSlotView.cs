using System;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using TMPro;
using UnityEngine;

namespace Features.Contracts.UI.Panels
{
    public class ContractSlotView : MonoBehaviour
    {
        public event Action<ContractSlotView> Clicked;

        [SerializeField] private SkinCard _card;
        [SerializeField] private GameObject _empty;
        [SerializeField] private TMP_Text _number;

        private void OnEnable()
        {
            _card.Clicked += CardClickHandle;
        }

        public void SetNumber(int number)
        {
            _number.SetText("{0}", number);
        }

        public void SetCard(SkinCardData data)
        {
            _card.gameObject.SetActive(true);
            _empty.SetActive(false);

            _card.SetData(data);
        }

        public void SetEmpty()
        {
            _card.Clear();
            _card.gameObject.SetActive(false);
            _empty.SetActive(true);
        }

        private void CardClickHandle(SkinCard sender)
        {
            Clicked?.Invoke(this);
        }

        private void OnDisable()
        {
            _card.Clicked -= CardClickHandle;
        }
    }
}
