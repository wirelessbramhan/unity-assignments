using ignt.sports.cricket.core;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.krafton.fantasysports.core
{
    [CreateAssetMenu(menuName = "UI/Data Holder/User UI Data", fileName = "UserData_New", order = 2)]
    public class UserUIDataSO : ScriptableObject
    {
        public string UserID;
        public FloatVariableSO UserCoins, UserCredits;
        public MatchList CurrentMatch;
        public League CurrentLeague;

        public Dictionary<MatchList, TeamData> UserMatches;
        public DateTime dateTimeTicks;
        public void StartSession(int startingCoins)
        {
            dateTimeTicks = DateTime.UtcNow;
            UserID = "user" + dateTimeTicks.ToShortDateString();
            
            UserCoins.Value = startingCoins;
            UserCredits.Value = 100;
        }

        public void SetMatch(MatchList current)
        {
            CurrentMatch = current;
        }

        public void AddMatch(MatchList match)
        {
            if (UserMatches.ContainsKey(match))
            {
                UserMatches[match] = null;
            }

            else
            {
                UserMatches.Add(match, null);
            }
        }

        //public void AddTeam(TeamData team, League leagueData)
        //{
        //    if (UserMatches.ContainsKey(leagueData))
        //    {
        //        UserMatches[leagueData] = team;
        //    }

        //    else
        //    {
        //        UserMatches.Add(leagueData, team);
        //    }
        //}

        public void ResetCredits()
        {
            UserCredits.Value = 100;
            //Debug.Log("Credits rest to :" + UserCredits.Value, this);
        }
    }
}
