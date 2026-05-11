using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace com.krafton.fantasysports.UI
{
    public class ScorecardHandler : MonoBehaviour
    {
        [SerializeField] private Image selectButton;
        [SerializeField] private List<RectTransform> playerCardRects;
        [SerializeField] private bool shouldExpand;

        public void ToggleList()
        {
            shouldExpand = !shouldExpand;
            ChangeList(shouldExpand);
        }

        private void ChangeList(bool expand)
        {
            if (playerCardRects.Count > 0 && playerCardRects[0] != null)
            {
                for (int i = 0; i < playerCardRects.Count; i++)
                {
                    playerCardRects[i].gameObject.SetActive(expand);
                }
            }
        }
    }
}
