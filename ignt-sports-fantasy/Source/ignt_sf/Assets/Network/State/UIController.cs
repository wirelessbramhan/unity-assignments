using System;
using UnityEngine;

namespace ignt.sports.cricket.network
{
    public class UIController : MonoBehaviour
    {
        public GameObject[] UIPanels;

        private void Awake()
        {
            foreach (var uiPanel in UIPanels)
            {
                uiPanel.SetActive(false);
            }
        }
    }
}
