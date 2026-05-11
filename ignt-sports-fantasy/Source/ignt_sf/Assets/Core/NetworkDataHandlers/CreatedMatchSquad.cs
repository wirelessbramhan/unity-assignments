using System;
using System.Collections.Generic;
using ignt.sports.cricket.core;
using UnityEngine;

namespace com.krafton.fantasysports.core
{
    [CreateAssetMenu(fileName = "Created Match Squad", menuName = "Network/Data Holder/Created Match Squad")]
    public class CreatedMatchSquad : ScriptableObject
    {
        public event Action<int> OnSquadUpdated;
        public List<SquadList>  playerList;

        public SquadList Captain;
        public SquadList ViceCaptain;
        
        public event Action<SquadList> OnCaptainSelected;
        public event Action<SquadList> OnViceCaptainSelected;
        public event Action<SquadList> OnCaptainDeselected;
        public event Action<SquadList> OnViceCaptainDeselected;
        
        public void SelectCaptain(SquadList playerData)
        {
            Captain = playerData;
            OnCaptainSelected?.Invoke(playerData);
        }

        public void SelectViceCaptain(SquadList playerData)
        {
            ViceCaptain = playerData;
            OnViceCaptainSelected?.Invoke(playerData);
        }
        
        public void DeselectCaptain()
        {
            Captain = null;
            OnCaptainDeselected?.Invoke(Captain);
        }
        
        public void DeselectViceCaptain()
        {
            ViceCaptain = null;
            OnViceCaptainDeselected?.Invoke(ViceCaptain);
        }
        public void ResetSquad()
        {
            playerList.Clear();
            UpdateSquad();
        }

        public void UpdateSquad()
        {
            OnSquadUpdated?.Invoke(playerList.Count);
        }

        public void AddPlayerData(SquadList playerData)
        {
            if (playerList.Count < 11)
            {
                playerList.Add(playerData);
                UpdateSquad();
            }
        }
        public void RemovePlayer(SquadList playerData)
        {
            playerList.Remove(playerData);
            UpdateSquad();
        }
    }
}