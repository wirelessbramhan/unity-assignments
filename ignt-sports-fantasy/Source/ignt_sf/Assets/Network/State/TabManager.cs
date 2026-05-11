using System;
using com.krafton.fantasysports.core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ignt.sports.cricket.network
{
    public class TabManager : MonoBehaviour
    {
        public TabButton[] tabs;
        public CreatedMatchSquad CreatedMatchSquad;
        public Credits Credits;
        public TextMeshProUGUI WkText;
        public TextMeshProUGUI BatText;
        public TextMeshProUGUI BowlText;
        public TextMeshProUGUI AllrounderText;
        public TextMeshProUGUI CreditsText;
        public TextMeshProUGUI headerText;

        private void Start()
        {
            ActivateTab(tabs[0]);
        }

        private void ActivateTab(TabButton selected)
        {
            foreach (var tab in tabs)
            {
                if (tab == selected)
                {
                    selected.panel.SetActive(true);
                    var tabColor = selected.GetComponent<Image>().color;
                    tabColor.a = 1;
                    selected.GetComponent<Image>().color = tabColor;
                }
                else
                {
                    tab.panel.SetActive(false);
                    var tabColor = tab.GetComponent<Image>().color;
                    tabColor.a = 0.0f;
                    tab.GetComponent<Image>().color = tabColor;
                }
            }

            switch (selected.tabType)
            {
                case TabType.Wkt:
                    headerText.text = "Pick 1-8 Wicket Keeper";
                    break;
                case TabType.Bat:
                    headerText.text = "Pick 1-8 Batsman";
                    break;
                case TabType.Bowl:
                    headerText.text = "Pick 1-8 Bowler";
                    break;
                case TabType.Allrounder:
                    headerText.text = "Pick 1-8 Allrounder";
                    break;
            }
        }

        private void OnEnable()
        {
            this.Subscribe<TabButton>("ActivateTab", ActivateTab);
            CreatedMatchSquad.OnSquadUpdated += OnSquadUpdated;
            Credits.OnCreditsUpdated += OnCreditsUpdated;
        }

        private void OnDisable()
        {
            this.UnsubscribeAll();
            CreatedMatchSquad.OnSquadUpdated -= OnSquadUpdated;
            Credits.OnCreditsUpdated -= OnCreditsUpdated;
        }
        
        private void OnCreditsUpdated(float value)
        {
            CreditsText.text = value.ToString("F1");
            Debug.Log(value);
        }
        
        private void OnSquadUpdated(int count)
        {
            int wkCount = 0;
            int batCount = 0;
            int bowlerCount = 0;
            int allrounderCount = 0;
            foreach (var player in CreatedMatchSquad.playerList)
            {
                if (player.role == "wk")
                {
                    wkCount++;
                }
                if (player.role == "bat")
                {
                    batCount++;
                }
                if (player.role == "bowl")
                {
                    bowlerCount++;
                }
                if (player.role == "all")
                {
                    allrounderCount++;
                }

                if (player.role == "wkbat")
                {
                    wkCount++;
                }
            }
            WkText.text = $"WK({wkCount})";
            BatText.text = $"BAT({batCount})";
            BowlText.text = $"Bowl({bowlerCount})";
            AllrounderText.text = $"AR({allrounderCount})";

        }
        

    }
}
