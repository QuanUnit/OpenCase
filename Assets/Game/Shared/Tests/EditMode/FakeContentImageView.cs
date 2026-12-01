using System.Collections.Generic;
using Shared.ContentLoading;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class FakeContentImageView : IContentImageView
    {
        public List<string> Calls { get; } = new List<string>();

        public Sprite ShownSprite { get; private set; }

        public bool IsSpriteVisible { get; private set; }

        public bool IsLoading { get; private set; }

        public void ShowSprite(Sprite sprite)
        {
            ShownSprite = sprite;
            IsSpriteVisible = true;
            Calls.Add("Show");
        }

        public void HideSprite()
        {
            ShownSprite = null;
            IsSpriteVisible = false;
            Calls.Add("Hide");
        }

        public void SetLoading(bool isLoading)
        {
            IsLoading = isLoading;
            Calls.Add(isLoading == true ? "LoadingOn" : "LoadingOff");
        }
    }
}
