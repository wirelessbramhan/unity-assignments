using System;
using System.Threading.Tasks;
using ignt.sports.cricket.core;
using ignt.sports.cricket.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace ignt.sports.cricket.network
{
    public class MatchListSpawner : MonoBehaviour
    {
        public UpcomingMatchResponse MatchResponse;
        public UpcomingMatch MatchData;
        [SerializeField]
        private MatchCardPrefab matchCardPrefab;
        [SerializeField]
        private RectTransform SpawnTarget;

        public void ShowMatches()
        {
            InstantiateMatches(MatchData.UpcomingMatchResponse);
        }      
        private void OnEnable()
        {
            MatchData.OnUpcomingMatchReceived += InstantiateMatches;
        }
        
        private void OnDisable()
        {
            MatchData.OnUpcomingMatchReceived -= InstantiateMatches;
        }


        private void InstantiateMatches(UpcomingMatchResponse response)
        {
            //_= InstantiateMatchesAsync(response);   
            Instantiate(response);
        }

        // private async Awaitable InstantiateMatchesAsync(UpcomingMatchResponse response)
        // {
        //     foreach (Transform child in transform) Destroy(child.gameObject);
        //     MatchResponse = response;
        //     foreach (var match in response.responseData.match_list)
        //     {
        //         var matchCard = await InstantiateAsync(matchCardPrefabPrefab, transform);
        //         matchCard[0].match = match;
        //         matchCard[0].Init();
        //     }
        // }

        private void Instantiate(UpcomingMatchResponse response)
        {
            foreach (Transform child in SpawnTarget.transform) Destroy(child.gameObject);
            MatchResponse = response;
            for (int i = 0; i < response.responseData.match_list.Count; i++)
            {
                if (i < response.responseData.match_list.Count - 1)
                {
                    var matchData = response.responseData.match_list[i];
                    var matchCard = Instantiate(matchCardPrefab, SpawnTarget);
                    matchCard.match = matchData;
                    matchCard.Init();
                }

                else
                {
                    var matchData = response.responseData.match_list[i];
                    var matchCard = Instantiate(matchCardPrefab, SpawnTarget);
                    matchCard.match = matchData;
                    if(matchCard.TryGetComponent<CanvasGroup>(out var canvasGroup))
                    {
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                        canvasGroup.blocksRaycasts = true;
                    }
                }
            }
            
        }
    }
}
