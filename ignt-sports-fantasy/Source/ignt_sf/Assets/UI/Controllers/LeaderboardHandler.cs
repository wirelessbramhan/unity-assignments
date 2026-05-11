using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace com.krafton.fantasysports.UI
{
    [Serializable]
    public class LeaderboardData
    {
        public int responseCode;
        public string responseMessage;
        public LeaderboardResponse responseData;

        public LeaderboardData(int responseCode, string responseMessage, LeaderboardResponse responseData)
        {
            this.responseCode = responseCode;
            this.responseMessage = responseMessage;
            this.responseData = responseData;
        }

        public LeaderboardData()
        {
            this.responseCode = 1000;
            this.responseMessage = "success";
            this.responseData = new(1, 1);
        }
    }

    [Serializable]
    public class LeaderboardResponse
    {
        public int total_teams;
        public float current_over;
        public List<User> leaderboard_list;

        public LeaderboardResponse(int totalTeams, float currentOver)
        {
            total_teams = totalTeams;
            current_over = currentOver;
            leaderboard_list = new List<User>();
        }
    }

    [Serializable]
    public class User
    {
        public int rank;
        public int user_id;
        public string user_name;
        public string team_name;
        public string team_number;
        public int points;

        public User(int rank, int user_id, string user_name, string team_name, string team_number, int points)
        {
            this.rank = rank;
            this.user_id = user_id;
            this.user_name = user_name;
            this.team_name = team_name;
            this.team_number = team_number;
            this.points = points;
        }
    }

    public class LeaderboardHandler : MonoBehaviour
    {
        public LeaderboardData LeaderboardData;
        [SerializeField, TextArea]
        private string LeaderboardDataResponse;
        [SerializeField]
        private UserCard userCardPrefab;
        [SerializeField]
        private UserCard userSelf;
        [SerializeField]
        private List<User> userList;
        [SerializeField]
        private RectTransform spawnTarget;
        [SerializeField]
        private TextMeshProUGUI statusText;

        [ContextMenu("Make json")]
        public void SerialiseData()
        {
            LeaderboardData = new LeaderboardData();

            
            //Add some dummy data
            LeaderboardData.responseData.leaderboard_list = new List<User>();

            for (int i = 0; i < 20; i++)
            {
                User newUser = new(i, i, "user" + i, "team" + i, "T" + i, UnityEngine.Random.Range(100, 200));
                LeaderboardData.responseData.leaderboard_list.Add(newUser);
            }

            LeaderboardDataResponse = JsonUtility.ToJson(LeaderboardData, true);
        }

        [ContextMenu("Spawn Users")]
        public void DeserialiseData()
        {
            LeaderboardData = JsonUtility.FromJson<LeaderboardData>(LeaderboardDataResponse);

            if (LeaderboardData != null)
            {
                SpawnUsers(LeaderboardData);
            }
        }

        public void SpawnUsers(LeaderboardData data)
        {
            userList = new List<User>();
            var firstUser = data.responseData.leaderboard_list[0];
            userSelf.SetData(firstUser);
            userList.Add(firstUser);

            for (int i = 1; i < data.responseData.leaderboard_list.Count; i++)
            {
                var user = data.responseData.leaderboard_list[i];
                
                if (user != null)
                {
                    var card = Instantiate(userCardPrefab, spawnTarget);
                    card.SetData(user);

                    userList.Add(card.GetData());
                }
            }
        }

        public void RefreshLeaderboard()
        {
            statusText.text = "";
        }

    }
}
