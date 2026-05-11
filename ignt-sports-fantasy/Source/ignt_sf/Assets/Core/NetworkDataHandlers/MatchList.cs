using System;
using System.Collections.Generic;

namespace ignt.sports.cricket.core
{
    [Serializable]
    public class MatchList
    {
        public int match_id;
        public string competition_title;
        public string competition_season;
        public int match_start_at;
        public int reward;
        public TeamA team_a;
        public TeamB team_b;
    }
    
    public partial class ResponseData
    {
        public List<MatchList> match_list;
    }

    [Serializable]
    public class UpcomingMatchResponse
    {
        public int responseCode;
        public string responseMessage;
        public ResponseData responseData;
    }

    [Serializable]
    public class TeamA
    {
        public int team_id;
        public string name;
    }

    [Serializable]
    public class TeamB
    {
        public int team_id;
        public string name;
    }
}