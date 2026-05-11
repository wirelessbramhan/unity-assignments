using com.krafton.fantasysports.core;
using ignt.sports.cricket.core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.krafton.fantasysports
{
    public class PlayerCard : MonoBehaviour
    {
        [SerializeField]
        private PlayerData playerData;
        public Image PlayerIcon;
        public string PlayerType;
        public FloatVariableSO PlayerCredits;
        public float creditValue;
        public TextMeshProUGUI creditsText, pointsText, playerName, lastMatchStatus;
        [SerializeField]
        private bool isChosen;
        [SerializeField]
        private RectTransform FirstStagePanel, SecondStagePanel;
        [SerializeField]
        private Button CaptBtn, ViceBtn;
        [SerializeField]
        private Sprite Capt, CaptSelected, Vice, ViceSelected;
        public DataHandlerSO DataHandler;

        public void InitCard(PlayerData playerdata)
        {
            this.playerData = playerdata;
            SetData(playerData);
        }

        private void SetData(PlayerData data)
        {
            playerName.text = data.Name;
            PlayerType = data.PlayerRole;
            creditValue = data.FantasyRating;

            creditsText.text = creditValue.ToString();
            pointsText.text = data.TotalFantasyPoints.ToString();
            lastMatchStatus.gameObject.SetActive(data.PlayedLastMatch != 0);

            FirstStagePanel.gameObject.SetActive(true);
            SecondStagePanel.gameObject.SetActive(false);
        }

        private void DeductCost()
        {
            PlayerCredits.Value -= creditValue;
        }

        private void AddCost()
        {
            PlayerCredits.Value += creditValue;
        }

        public void SetPlayerChosen(bool isChosen)
        {
            this.isChosen = isChosen;
            playerData.isChosen = isChosen;

            if (isChosen)
            {
                DataHandler.AddPlayer(playerData);
                DeductCost();
            }

            else
            {
                DataHandler.RemovePlayer(playerData);
                AddCost();
            }
        }

        public void ChangeStage()
        {
            if (!isChosen)
            {
                gameObject.SetActive(false);
            }

            else
            {
                FirstStagePanel.gameObject.SetActive(!isChosen);
                SecondStagePanel.gameObject.SetActive(isChosen);
            }
        }

        public void SetCapt()
        {
            if (isChosen)
            {
                DataHandler.ClearCapt();

                DataHandler.SetCapt(this.playerData);
            }
        }

        public void SetVice()
        {
            if (isChosen)
            {
                DataHandler.ClearVice();

                DataHandler.SetVice(this.playerData);
            }
        }

        void Update()
        {
            CaptBtn.interactable = !(DataHandler.CurrentTeam.ViceCapt == this.playerData);
            ViceBtn.interactable = !(DataHandler.CurrentTeam.Capt == this.playerData);

            if (isChosen)
            {
                if (DataHandler.CurrentTeam.ViceCapt == this.playerData)
                {
                    ViceBtn.image.color = Color.green;
                }

                else
                {
                    ViceBtn.image.color = Color.white;
                }

                if (DataHandler.CurrentTeam.Capt == this.playerData)
                {
                    CaptBtn.image.color = Color.green;
                }

                else
                {
                    CaptBtn.image.color = Color.white;
                }
            }
        }
    }
}
