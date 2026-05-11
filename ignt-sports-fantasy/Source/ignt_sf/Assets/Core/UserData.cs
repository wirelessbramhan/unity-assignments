using ignt.sports.cricket.core;
using System;
using System.Collections.Generic;

namespace com.krafton.fantasysports.core
{
    [System.Serializable]
    public class MatchSeries
    {
        public UpcomingMatchResponse Response;
        public List<MatchList> UpcomingMatches;

        public MatchSeries(UpcomingMatchResponse response)
        {
            Response = response;
            UpcomingMatches = new List<MatchList>();

            for (int i = 0; i < response.responseData.match_list.Count; i++)
            {
                var match = response.responseData.match_list[i];
                
                //Sorting logic
                if (match.match_start_at > 0)
                {
                    UpcomingMatches.Add(match);
                }
            }
        }

        public MatchList GetMatch(int index)
        {
            return UpcomingMatches[index];
        }
    }

    [System.Serializable]
    public class PrizeLeagueData
    {
        public List<League> LeagueList;

        public PrizeLeagueData(LeagueListResponse leagueList)
        {
            foreach (var leagueResponse in leagueList.responseData.league_list)
            {
                League league = new(leagueResponse);
                LeagueList.Add(league);
            }
        }

        public League GetLeague(int index)
        {
            return LeagueList[index];
        }
    }

    [Serializable]
    public class League
    {

        public int league_id;
        public int prize_pool;
        public int entry_fee;
        public int team_limit;
        public int user_team_count;
        public int teams_joined;
        public PrizeDistribution prize_distribution;

        public League(LeagueList leagueList)
        {
            league_id = leagueList.league_id;
            prize_pool = leagueList.prize_pool;
            entry_fee = leagueList.entry_fee;
            team_limit = leagueList.team_limit;
            user_team_count = leagueList.user_team_count;
            teams_joined = leagueList.teams_joined;
            prize_distribution = leagueList.prize_distribution;
        }
    }

    [System.Serializable]
    public class TeamData
    {
        public string NameCode;
        public List<PlayerData> Players;
        public int PlayerCount => Players.Count;
        public PlayerData Capt, ViceCapt;

        public TeamData(string TeamName)
        {
            this.NameCode = TeamName;
            Players = new();
            Capt = null;
            ViceCapt = null;
        }

        public void AddPlayerData(PlayerData PlayerData)
        {
            if (Players.Count < 11)
            {
                Players.Add(PlayerData);
            }
        }

        public void RemovePlayer(PlayerData PlayerData)
        {
            Players.Remove(PlayerData);
        }

        public void ResetPlayers()
        {
            Players.Clear();
        }

        public void SetCaptain(PlayerData capt)
        {
            Capt = capt;
        }

        public void SetVice(PlayerData vice)
        {
            ViceCapt = vice;
        }
    }
    
    public enum PlayerType
    {
        allrounder,
        batsman,
        wicketkeeper,
        bowler
    }

    [System.Serializable]
    public class PlayerData
    {
        public string Name;
        public int PlayerID;
        public string PlayerName;
        public string PlayerRole;
        public int TeamID;
        public float FantasyRating;
        public int TotalFantasyPoints;
        public int PlayedLastMatch;
        public bool isChosen;

        public PlayerData(SquadList squadListResponse)
        {
            PlayerID = squadListResponse.player_id;
            PlayerName = squadListResponse.player_name;
            PlayerRole = squadListResponse.role;
            TeamID = squadListResponse.team_id;
            FantasyRating = squadListResponse.fantasy_rating;
            TotalFantasyPoints = squadListResponse.total_fantasy_points;
            PlayedLastMatch = squadListResponse.played_last_match;
            isChosen = false;
            Name = PlayerName;
        }
    }
}
