using Features.Cases.Data;
using Shared.ContentLoading;
using TMPro;
using UnityEngine;

namespace Features.Levels.UI.Panels
{
    public class LevelRewardView : MonoBehaviour
    {
        [SerializeField] private AsyncImage _icon;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _count;

        public void SetView(string caseName, int openings, ContentImageSource icon)
        {
            _icon.Bind(icon);
            _name.text = caseName;
            _count.text = FreeOpeningsFormatter.Format(openings);
        }
    }
}
