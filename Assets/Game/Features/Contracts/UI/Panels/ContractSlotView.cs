using System;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using UnityEngine;

namespace Features.Contracts.UI.Panels
{
    public class ContractSlotView : MonoBehaviour
    {
        public event Action<ContractSlotView> Clicked;

        [SerializeField] private SkinCard _card;
        [SerializeField] private GameObject _empty;
        [SerializeField] private GameObject _nextMarker;

        private void OnEnable()
        {
            _card.Clicked += CardClickHandle;
        }

        public void SetCard(SkinCardData data)
        {
            _card.gameObject.SetActive(true);
            _empty.SetActive(false);
            _nextMarker.SetActive(false);

            _card.SetData(data);
        }

        public void SetEmpty(bool isNext)
        {
            _card.Clear();
            _card.gameObject.SetActive(false);
            _empty.SetActive(true);
            _nextMarker.SetActive(isNext);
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
