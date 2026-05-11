using System;
using System.Collections.Generic;
using System.Globalization;
using com.krafton.fantasysports.core;
using ignt.sports.cricket.core;
using UnityEngine;
using UnityEngine.UI;

namespace ignt.sports.cricket.network
{
    public class TeamCreationPage : MonoBehaviour
    {
        public Credits Credits;
        public PlayerCardPrefab PlayerCardPrefab;
        public MatchSquadSO MatchSquadSo;
        public CreatedMatchSquad CreatedMatchSquad;
        
        public Transform WKRoster;
        public Transform BatRoster;
        public Transform BowlRoster;
        public Transform AllRoster;
        
        public Image[] playerCountIndicators;
        
        public Button NextBtn;

        private void Start()
        {
            CreatedMatchSquad.ResetSquad();

            Credits.value = 100.0f;
        }

        public void OnEnable()
        {
            InstantiatePlayerCards();
            CreatedMatchSquad.OnSquadUpdated += OnSquadUpdated;
        }

        private void OnDisable()
        {
            CreatedMatchSquad.OnSquadUpdated -= OnSquadUpdated;
        }

        private void OnSquadUpdated(int count)
        {
            foreach (var indicator in playerCountIndicators)
            {
                indicator.color = new Color(1, 1, 1, 0.3f);
            }
            for (int i = 0; i < count; i++)
            {
                playerCountIndicators[i].color = new Color(1, 1, 1, 1);
            }
            
            if(count >= 11) NextBtn.interactable = true;
            else NextBtn.interactable = false;
        }

        private void InstantiatePlayerCards()
        {
            ClearRoster();

            foreach (var player in MatchSquadSo.MatchSquadResponse.responseData.squad_list)
            {
                var playerCard = Instantiate(PlayerCardPrefab);
                playerCard.Init(player);
                if (player.role == "wk")
                {
                    playerCard.transform.SetParent(WKRoster);
                }
                else if (player.role == "bat")
                {
                    playerCard.transform.SetParent(BatRoster);
                }
                else if (player.role == "bowl")
                {
                    playerCard.transform.SetParent(BowlRoster);
                }
                else if (player.role == "all")
                {
                    playerCard.transform.SetParent(AllRoster);
                }
                else if (player.role == "wkbat")
                {
                    playerCard.transform.SetParent(WKRoster);
                }
            }
        }

        private void ClearRoster()
        {
            foreach (Transform child in WKRoster)
            {
                Destroy(child.gameObject);
            }

            foreach (Transform child in BatRoster)
            {
                Destroy(child.gameObject);
            }

            foreach (Transform child in BowlRoster)
            {
                Destroy(child.gameObject);
            }

            foreach (Transform child in AllRoster)
            {
                Destroy(child.gameObject);
            }
        }
    }
}
