using System;
using com.krafton.fantasysports.core;
using ignt.sports.cricket.core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ignt.sports.cricket.UI
{
    public class MatchCardPrefab : MonoBehaviour
    {
        public MatchList match;
        public Leagues leagues;

        public int matchID;
        public TextMeshProUGUI competitionTitle;
        public TextMeshProUGUI matchStartAtDate;
        public TextMeshProUGUI matchStartAtTime;
        public TextMeshProUGUI reward;
        public TextMeshProUGUI teamAName;
        public TextMeshProUGUI teamBName;
        public Button joinButton;

        public void Init()
        {
            matchID = match.match_id;
            competitionTitle.text = match.competition_title + " " + match.competition_season;

            var dateTimeOffsetFromSeconds =
                DateTimeOffset.FromUnixTimeSeconds(match.match_start_at);
            
            //convert to local time
            var localTime = dateTimeOffsetFromSeconds.ToLocalTime();
            var localDate = localTime.Date;
            var today = DateTime.Today;

            //Find the time left in seconds until the match starts
            var timeLeftSeconds = (int) (match.match_start_at - DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            
            //Find time left in datetime format
            var timeLeft = TimeSpan.FromSeconds(timeLeftSeconds);

            //If the time left is less than 12 hours, show countdown
            if (timeLeftSeconds < 14400)
            {
                matchStartAtDate.text = $"{timeLeft.Hours}h : {timeLeft.Minutes}m";
                matchStartAtDate.color = Color.red;
            }
            else if (localDate == today)
            {
                matchStartAtDate.text = "Today";
            }
            else if (localDate == today.AddDays(1))
            {
                matchStartAtDate.text = "Tomorrow";
            }
            else
            {
                matchStartAtDate.text = localTime.ToString("dd MMM");
            }

            matchStartAtTime.text = localTime.ToString("h:mm tt");
            reward.text = match.reward.ToString();
            teamAName.text = match.team_a.name;
            teamBName.text = match.team_b.name;
        }

        public void OnJoinButtonClicked()
        {
            leagues.teamAName = teamAName.text;
            leagues.teamBName = teamBName.text;
            leagues.matchStarDate = matchStartAtDate.text;
            leagues.matchStartTime = matchStartAtTime.text;
            leagues.LoadLeagueList(matchID);
        }
    }
}