using System;
using System.Collections.Generic;

namespace ignt.sports.cricket.core
{
    [Serializable]
    public class MatchSquadResponse
    {
        public int responseCode;
        public string responseMessage;
        public ResponseData responseData;
    }
    [Serializable]
    public partial class ResponseData
    {
        public List<SquadList> squad_list;
    }
    [Serializable]
    public class SquadList
    {
        public int player_id;
        public string player_name;
        public string role;
        public int team_id;
        public float fantasy_rating;
        public int total_fantasy_points;
        public int played_last_match;
        
    }
    
    
}