using System;
using System.Collections.Generic;
using ignt.sports.cricket.core;
using ignt.sports.cricket.network;
using UnityEngine;

namespace com.krafton.fantasysports.core
{
    [CreateAssetMenu(fileName = "LeagueList", menuName = "UI/Data Holder/League List")]
    public class Leagues : ScriptableObject
    {
        public ApiValues ApiValues;
        public LeagueListResponse LeagueListResponse;
        
        public string teamAName;
        public string teamBName;
        public string matchStarDate;
        public string matchStartTime;
        
        //public event Action OnLeaguePageLoaded;
        public event Action OnLeagueListReceived;
        
        private async Awaitable<LeagueListResponse> GetLeagueList(int matchId)
        {
            var networkHandler = new NetworkHandler(new JsonSerializationOption());
            var response = await networkHandler.Get<LeagueListResponse>(ApiValues.ApiUrl+ApiValues.GetLeagueListUrl);
            OnLeagueListReceived?.Invoke();
            LeagueListResponse = response;
            return response;
        }

        public void LoadLeagueList(int matchId)
        {
            _ = GetLeagueList(matchId);
        }
    }
    
    [Serializable]
    public class LeagueList
    {

        public int league_id;
        public int prize_pool;
        public int entry_fee;
        public int team_limit;
        public int user_team_count;
        public int teams_joined;
        public PrizeDistribution prize_distribution;
    }

    [Serializable]
    public class PrizeDistribution
    {
        public int A;
        public int B;
        public int C;
        public int D;
    }

    [Serializable]
    public class ResponseData
    {
        public List<LeagueList> league_list;
    }

    [Serializable]
    public class LeagueListResponse
    {
        public int responseCode;
        public string responseMessage;
        public ResponseData responseData;
    }
}
