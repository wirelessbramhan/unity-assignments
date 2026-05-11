using System;
using com.krafton.fantasysports.core;
using com.krafton.fantasysports.UI;
using UnityEngine;

namespace ignt.sports.cricket.network
{
    public class LeagueListSpawner : MonoBehaviour
    {
        
        public Leagues leagues;
        public LeagueCardPrefab leagueCardPrefab;
        [SerializeField] private RectTransform spawnTarget;

        private void OnEnable()
        {
            leagues.OnLeagueListReceived += InstantiateLeagues;
        }

        private void OnDisable()
        {

            leagues.OnLeagueListReceived -= InstantiateLeagues;
        }

        void Start()
        {
            InstantiateLeagues();
        }


        public void InstantiateLeagues()
        {
            Instantiate();
        }

        private void Instantiate()
        {
            foreach (Transform child in spawnTarget.transform)
            {
                Destroy(child.gameObject);
            } 
            
            for (int i = 0; i < leagues.LeagueListResponse.responseData.league_list.Count; i++)
            {
                var leagueData = leagues.LeagueListResponse.responseData.league_list[i];
                var leagueCard = Instantiate(leagueCardPrefab, spawnTarget.transform);
                leagueCard.league = leagueData;
                //leagueCard.Init();
            }
        }
        
    }
}
