using System;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Contracts.UI.Panels
{
    public class ContractSlotView : MonoBehaviour
    {
        public event Action<ContractSlotView> Clicked;
        public event Action EmptyClicked;

        [SerializeField] private SkinCard _card;
        [SerializeField] private GameObject _empty;
        [SerializeField] private GameObject _nextMarker;
        [SerializeField] private Button _emptyButton;

        private bool _isNext;

        private void OnEnable()
        {
            _card.Clicked += CardClickHandle;
            _emptyButton.onClick.AddListener(EmptyButtonClickHandle);
        }

        public void SetCard(SkinCardData data)
        {
            _card.gameObject.SetActive(true);
            _empty.SetActive(false);
            _nextMarker.SetActive(false);
            _isNext = false;

            _card.SetData(data);
        }

        public void SetEmpty(bool isNext)
        {
            _card.Clear();
            _card.gameObject.SetActive(false);
            _empty.SetActive(true);
            _nextMarker.SetActive(isNext);
            _isNext = isNext;
        }

        private void CardClickHandle(SkinCard sender)
        {
            Clicked?.Invoke(this);
        }

        private void EmptyButtonClickHandle()
        {
            if (_isNext == false)
            {
                return;
            }

            EmptyClicked?.Invoke();
        }

        private void OnDisable()
        {
            _card.Clicked -= CardClickHandle;
            _emptyButton.onClick.RemoveListener(EmptyButtonClickHandle);
        }
    }
}
