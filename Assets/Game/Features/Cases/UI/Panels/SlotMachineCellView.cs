using Features.SlotMachine.UI;
using Shared.UI.Layout;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Cases.UI.Panels
{
    public class SlotMachineCellView : MonoBehaviour
    {
        public LayoutElement LayoutElement => _layoutElement;
        public HorizontalSlotMachine SlotMachine => _slotMachine;
        public UniformScaleFitter ScaleFitter => _scaleFitter;
        public float DesignHeight => _scaleFitter.Target.rect.height;
        public float CompactDesignHeight => _compactDesignHeight;

        [SerializeField] private LayoutElement _layoutElement;
        [SerializeField] private UniformScaleFitter _scaleFitter;
        [SerializeField] private HorizontalSlotMachine _slotMachine;
        [SerializeField, Min(0f)] private float _compactDesignHeight = 232f;
    }
}
