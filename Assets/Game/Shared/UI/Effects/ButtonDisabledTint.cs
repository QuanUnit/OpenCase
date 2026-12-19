using System;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Effects
{
    [Serializable]
    public class ButtonDisabledTint
    {
        public Graphic Graphic => _graphic;
        public Color Color => _color;

        [SerializeField] private Graphic _graphic;
        [SerializeField] private Color _color;
    }
}
