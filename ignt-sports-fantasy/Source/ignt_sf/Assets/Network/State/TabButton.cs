using System;
using com.krafton.fantasysports.core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ignt.sports.cricket.network
{
    public class TabButton : MonoBehaviour
    {
        public TabType tabType;
        public GameObject panel;
        private Button button;
        private void Awake()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(TabClicked);
            
        }

        private void OnDestroy()
        {
            button.onClick.RemoveListener(TabClicked);
        }

        

        

        private void TabClicked()
        {
            MessageBus.Raise("ActivateTab", this);
        }
    }

    public enum TabType
    {
        Wkt,
        Bat,
        Allrounder,
        Bowl
    }
}
