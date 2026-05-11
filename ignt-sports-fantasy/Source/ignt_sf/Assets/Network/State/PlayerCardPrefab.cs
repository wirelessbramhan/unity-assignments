using System;
using com.krafton.fantasysports.core;
using ignt.sports.cricket.core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ignt.sports.cricket.network
{
    public class PlayerCardPrefab : MonoBehaviour
    {
        public Credits credits;
        public CreatedMatchSquad createdMatchSquad;
        public SquadList playerData;
        public Image playerIcon;
        public TextMeshProUGUI playerName;
        public TextMeshProUGUI role;
        public TextMeshProUGUI fantasyRating;
        public TextMeshProUGUI totalFantasyPoints;
        public TextMeshProUGUI playedLastMatch;
        public Button addOrRemovePlayer;
        public bool isAdded;
        
        public Sprite WKSprite;
        public Sprite BatsmanSprite;
        public Sprite BowlerSprite;
        public Sprite AllRounderSprite;
        public Sprite AddIcon;
        public Sprite RemoveIcon;


        private void OnEnable()
        {
            OnCreditsUpdated(credits.value);
            credits.OnCreditsUpdated += OnCreditsUpdated;
        }
        private void OnDisable()
        {
           credits.OnCreditsUpdated -= OnCreditsUpdated;
        }
        
        private void OnCreditsUpdated(float obj)
        {
            if(isAdded) return;
            if (credits.value < playerData.fantasy_rating)
            {
                addOrRemovePlayer.interactable = false;
                GetComponent<Image>().color = new Color(0.57f, 0.57f, 0.57f, 1);
            }
            else
            {
                addOrRemovePlayer.interactable = true;
                GetComponent<Image>().color = Color.white;
            }
        }

        public void Init(SquadList squadList)
        {
            playerData = squadList;

            switch (squadList.role)
            {
                case "bat":
                    playerIcon.sprite = BatsmanSprite;
                    break;
                case "bow":
                    playerIcon.sprite = BowlerSprite;
                    break;
                case "wk":
                    playerIcon.sprite = WKSprite;
                    break;
                case "allrounder":
                    playerIcon.sprite = AllRounderSprite;
                    break;
            }

            playerName.text = squadList.player_name;
            role.text = squadList.role.ToUpper();
            totalFantasyPoints.text = squadList.fantasy_rating.ToString();
            fantasyRating.text = squadList.total_fantasy_points.ToString();

            if (squadList.played_last_match == 1)
            {
                playedLastMatch.text = "Played Last Match";
                playedLastMatch.gameObject.SetActive(true);
            }
            else
            {
                playedLastMatch.gameObject.SetActive(false);
            }
            
            addOrRemovePlayer.onClick.AddListener(AddOrRemovePlayer);
        }

        private void AddOrRemovePlayer()
        {
            if (isAdded)
            {
                RemovePlayer();
                //when clicked toggle icons and add or remove player from created match squad
                
            }
            else
            {
                AddPlayer();
                
            }
        }

        private void AddPlayer()
        {
            if (createdMatchSquad.playerList.Count < 11)
            {
                createdMatchSquad.AddPlayerData(playerData);
                isAdded = true;
                addOrRemovePlayer.image.sprite = RemoveIcon;
                GetComponent<Image>().color = new Color(0.9f, 1, 0.93f, 1);
                
                credits.RemoveCredits(playerData.fantasy_rating);
            }
        }

        private void RemovePlayer()
        {
            createdMatchSquad.RemovePlayer(playerData);
            isAdded = false;
            addOrRemovePlayer.image.sprite = AddIcon;
            GetComponent<Image>().color = Color.white;
            credits.AddCredits(playerData.fantasy_rating);

        }

        private void OnDestroy()
        {
            addOrRemovePlayer.onClick.RemoveListener(AddOrRemovePlayer);
        }
    }
}