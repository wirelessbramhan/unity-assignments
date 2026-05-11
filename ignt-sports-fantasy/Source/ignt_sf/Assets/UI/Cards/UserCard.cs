using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.krafton.fantasysports.UI
{
    [Serializable]
    public class LiveDetails
    {
        public int responseCode;
        public string responseMessage;
        public LiveDetailsResponse responseData;
    }

    [Serializable]
    public class LiveDetailsResponse
    {
        public int match_id;
        public int status;
        public int game_state;
        public string status_note;
        public int batting_team_id;
        public int fielding_team_id;
        public int live_innning_number;
        public string day_remaining_over;
        public LiveScore live_score;
    }

    [Serializable]
    public class LiveScore
    {
        public int runs;
        public float overs;
        public int wickets;
        public int target;
        public float runRate;
        public float required_runrate;
        public TeamLiveData[] teams;
        public string[] over_events;
    }

    [Serializable]
    public class TeamLiveData
    {
        public int team_id;
        public string scores;
        public float overs;
    }

    public abstract class PlayerDetailsLiveBase
    {
        public string name;
    }

    [Serializable]
    public class BatsmanDetails : PlayerDetailsLiveBase
    {
        public int batsman_id;
        public int runs;
        public int balls_faced, fours, sixes;
        public float strike_rate;
    }

    [Serializable]
    public class BowlerDetails : PlayerDetailsLiveBase
    {
        public int bowler_id;
        public float overs;
        public int runs_conceded, wickets, maidens;
        public float econ;
    }


    /*{
   "responseCode": 10000,
   "responseMessage": "Success",
   "responseData": {
      "match_id": 92350,
      "status": 3,
      "game_state": 3,
      "status_note": "Delhi elected to bowl",
      "batting_team_id": 12975,
      "fielding_team_id": 12995,
      "live_inning_number": 1,
      "day_remaining_over": "",
      "live_score": {
         "runs": 267,
         "overs": 47.5,
         "wickets": 6,
         "target": 0,
         "runrate": 5.58,
         "required_runrate": ""
      },
      "teams": [
         {
            "team_id": 12975,
            "scores": "267/6",
            "overs": "47.5"
         },
         {
            "team_id": 12995,
            "scores": "",
            "overs": ""
         }
      ],
      "batsmen": [
         {
            "name": "Kalidindi Raju",
            "batsman_id": 152734,
            "runs": 5,
            "balls_faced": 6,
            "fours": 1,
            "sixes": 0,
            "strike_rate": "83.33"
         },
         {
            "name": "SDNV Prasad",
            "batsman_id": 145107,
            "runs": 10,
            "balls_faced": 8,
            "fours": 1,
            "sixes": 0,
            "strike_rate": "125.00"
         }
      ],
      "bowlers": [
         {
            "name": "Navdeep Saini",
            "bowler_id": 53988,
            "overs": 8.5,
            "runs_conceded": 69,
            "wickets": 0,
            "maidens": 0,
            "econ": "7.81"
         },
         {
            "name": "Prince Yadav",
            "bowler_id": 135731,
            "overs": 10,
            "runs_conceded": 41,
            "wickets": 3,
            "maidens": 2,
            "econ": "4.10"
         }
      ],
      "over_events": [
         0,
         "w",
         "1wd",
         0,
         4
      ]
   }
}*/
    public class UserCard : MonoBehaviour
    {
        [SerializeField] private User userData;
        [SerializeField] private TextMeshProUGUI userName, teamNumber, pointsAcquired, teamRank;
        [SerializeField] private Image userIcon;

        public void SetData(User userData)
        {
            this.userData = userData;
            userName.text = userData.user_name;
            teamNumber.text = userData.team_number;
            pointsAcquired.text = userData.points.ToString();
            teamRank.text = userData.rank.ToString();
        }

        public void SetData(User userData, Sprite icon)
        {
            this.userData = userData;
            userName.text = userData.user_name;
            teamNumber.text = userData.team_number;
            pointsAcquired.text = userData.points.ToString();
            teamRank.text = userData.rank.ToString();
            userIcon.sprite = icon;
        }

        public User GetData()
        {
            return userData;
        }
    }
}
