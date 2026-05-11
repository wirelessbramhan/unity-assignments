using ignt.sports.cricket.core;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.krafton.fantasysports.core
{
    [System.Serializable()]
    public class GameData
    {
        public int PlayerCoins;
        public int CurrentDay;
        public long LastClaimTicks;
        public string UserName;

        public GameData(string username, int startingCoins)
        {
            UserName = username;
            PlayerCoins = startingCoins;
        }

        public bool CanClaim()
        {
            DateTime now = DateTime.UtcNow;
            DateTime lastClaim = new DateTime(LastClaimTicks);
            if (LastClaimTicks == 0)
                return true;
            return (now - lastClaim).TotalHours >= 24;
        }
    }

    [CreateAssetMenu(fileName = "MasterDH_default", menuName = "UI/Data/Master Data Holder", order = 5)]
    public class DataHandlerSO : ScriptableObject
    {
        public UserUIDataSO UserDataSO;
        public GameData UserData;
        public Dictionary<League, TeamData> LeagueTeamDict;
        public Dictionary<MatchSeries, PrizeLeagueData> MatchLeagueDict;
        public MatchList CurrentMatch;
        public League CurrentLeague;
        public TeamData CurrentTeam;
        public bool HasMaxWktKeepers;

        [ContextMenu("Create Team")]
        public void CreateTeam()
        {
            CurrentTeam = new("Team 1");
            HasMaxWktKeepers = false;
        }

        public void AddPlayer(PlayerData player)
        {
            CurrentTeam.AddPlayerData(player);
        }

        public void RemovePlayer(PlayerData player)
        {
            CurrentTeam.RemovePlayer(player);
        }

        public void SetCapt(PlayerData capt)
        {
            CurrentTeam.Capt = capt;
        }

        public void ClearCapt()
        {
            CurrentTeam.Capt = null;
        }

        public void SetVice(PlayerData vice)
        {
            CurrentTeam.ViceCapt = vice;
        }

        public void ClearVice()
        {
            CurrentTeam.ViceCapt = null;
        }
    }
}
