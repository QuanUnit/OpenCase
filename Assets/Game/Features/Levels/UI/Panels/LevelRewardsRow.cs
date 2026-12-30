using System.Collections.Generic;
using Shared.ContentLoading;
using TMPro;
using UnityEngine;

namespace Features.Levels.UI.Panels
{
    public class LevelRewardsRow : MonoBehaviour
    {
        [SerializeField] private List<AsyncImage> _icons = new List<AsyncImage>();
        [SerializeField] private TMP_Text _total;
        [SerializeField] private string _totalFormat = "{0} FREE CASES";

        public void SetView(IReadOnlyList<ContentImageSource> icons, int openings)
        {
            for (var index = 0; index < _icons.Count; index++)
            {
                var isActive = index < icons.Count;

                _icons[index].gameObject.SetActive(isActive);

                if (isActive == true)
                {
                    _icons[index].Bind(icons[index]);
                }
            }

            _total.text = string.Format(_totalFormat, openings);
        }
    }
}
