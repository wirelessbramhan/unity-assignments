using System;
using com.krafton.fantasysports.core;
using ignt.sports.cricket.core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ignt.sports.cricket.network
{
    public class CaptainViceCaptainPrefab: MonoBehaviour
    {
        public CreatedMatchSquad CreatedMatchSquad;
        public SquadList playerData;
        public Image playerIcon;
        public TextMeshProUGUI playerName;
        public TextMeshProUGUI role;
        public TextMeshProUGUI totalFantasyPoints;
        public Sprite BatsmanSprite, BowlerSprite, WKSprite, AllRounderSprite;
        public TextMeshProUGUI playedLastMatch;
        public Button CaptainButton;
        public Image CaptainImageBackground;
        public Button ViceCaptainButton;
        public Image ViceCaptainImageBackground;
        public bool isCaptain;
        public bool isViceCaptain;

        private void Awake()
        {
            CaptainButton.onClick.AddListener(CaptainButtonClicked);
            ViceCaptainButton.onClick.AddListener(ViceCaptainButtonClicked);
        }

        private void OnDestroy()
        {
            CaptainButton.onClick.RemoveListener(CaptainButtonClicked);
            ViceCaptainButton.onClick.RemoveListener(ViceCaptainButtonClicked);
        }

        private void OnEnable()
        {
            ResetCaptainAndViceCaptain();
            CaptainImageBackground.color = Color.white;
            ViceCaptainImageBackground.color = Color.white;
            CreatedMatchSquad.OnCaptainSelected += CaptainSelected;
            CreatedMatchSquad.OnViceCaptainSelected += ViceCaptainSelected;
            CreatedMatchSquad.OnCaptainDeselected += CaptainDeSelected;
            CreatedMatchSquad.OnViceCaptainDeselected += ViceCaptainDeSelected;
        }


        private void OnDisable()
        {
            CreatedMatchSquad.OnCaptainSelected -= CaptainSelected;
            CreatedMatchSquad.OnViceCaptainSelected -= ViceCaptainSelected;
            CreatedMatchSquad.OnCaptainDeselected -= CaptainDeSelected;
            CreatedMatchSquad.OnViceCaptainDeselected -= ViceCaptainDeSelected;
        }

        private void ResetCaptainAndViceCaptain()
        {
            ViceCaptainDeSelected(null);
            CaptainDeSelected(null);
        }

        private void ViceCaptainDeSelected(SquadList obj)
        {
            ViceCaptainImageBackground.color = Color.white;
            //ViceCaptainButton.interactable = true;
            isViceCaptain = false;

            if (isViceCaptain || isCaptain)
            {
                GetComponent<Image>().color = new Color(0.9f, 1, 0.93f, 1f);
            }
            else
            {
                GetComponent<Image>().color = Color.white;
            }
        }

        private void CaptainDeSelected(SquadList obj)
        {
            CaptainImageBackground.color = Color.white;
            GetComponent<Image>().color = Color.white;
            //CaptainButton.interactable = true;
            isCaptain = false;
            if (isViceCaptain || isCaptain)
            {
                GetComponent<Image>().color = new Color(0.9f, 1, 0.93f, 1f);
            }
            else
            {
                GetComponent<Image>().color = Color.white;
            }
        }


        
        private void ViceCaptainSelected(SquadList obj)
        {
            if (obj == playerData)
            {
                ViceCaptainImageBackground.color = Color.black;
               
                isViceCaptain = true;
            }
            else
            {
                ViceCaptainImageBackground.color = Color.white;
                isViceCaptain = false;
            }

            if (isCaptain || isViceCaptain)
            {
                GetComponent<Image>().color = new Color(0.9f, 1, 0.93f, 1f);
            }
            else
            {
                GetComponent<Image>().color = Color.white;
            }

        }


        private void CaptainSelected(SquadList obj)
        {
            if (obj == playerData)
            {
                CaptainImageBackground.color = Color.black;
             
                isCaptain = true;
            }
            else
            {
                CaptainImageBackground.color = Color.white;
                GetComponent<Image>().color = Color.white;
                isCaptain = false;
            }
            
            if (isCaptain || isViceCaptain)
            {
                GetComponent<Image>().color = new Color(0.9f, 1, 0.93f, 1f);
            }
            else
            {
                GetComponent<Image>().color = Color.white;
            }
        }


        private void CaptainButtonClicked()
        {
            if(isViceCaptain) return;
            if (isCaptain)
            {
                CreatedMatchSquad.DeselectCaptain();
            }
            else
            {
                CreatedMatchSquad.SelectCaptain(playerData);
            }
        }
        
        private void ViceCaptainButtonClicked()
        {
            if(isCaptain) return;
            if (isViceCaptain)
            {
                CreatedMatchSquad.DeselectViceCaptain();
            }
            else
            {
                CreatedMatchSquad.SelectViceCaptain(playerData);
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


            if (squadList.played_last_match == 1)
            {
                playedLastMatch.text = "Played Last Match";
                playedLastMatch.gameObject.SetActive(true);
            }
            else
            {
                playedLastMatch.gameObject.SetActive(false);
            }
        }
    }
}