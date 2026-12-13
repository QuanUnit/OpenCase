using UnityEngine;
using UnityEngine.UI;

namespace Features.SlotMachine.UI
{
    public abstract class Slot : MonoBehaviour
    {
        public LayoutElement LayoutElement => _layoutElement;

        [SerializeField] private LayoutElement _layoutElement;

        public abstract void SetDimmed(bool isDimmed);

        public abstract void ResetState();
    }
}
