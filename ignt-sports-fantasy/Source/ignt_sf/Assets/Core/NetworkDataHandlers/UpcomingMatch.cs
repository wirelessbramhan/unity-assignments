using System;
using System.Collections.Generic;
using ignt.sports.cricket.network;
using UnityEngine;

namespace ignt.sports.cricket.core
{
    [CreateAssetMenu(fileName = "UpcomingMatch", menuName = "UI/Data Holder/Upcoming Match Data", order = 1)]
    public class UpcomingMatch : ScriptableObject
    {
        public ApiValues ApiValues;
        public UpcomingMatchResponse UpcomingMatchResponse, UpcomingMatchDefault;
        
        public event Action<UpcomingMatchResponse> OnUpcomingMatchReceived;

        private async Awaitable<UpcomingMatchResponse> GetUpcomingMatches()
        {
            var networkHandler = new NetworkHandler(new JsonSerializationOption());
            var response = await networkHandler.Get<UpcomingMatchResponse>(ApiValues.ApiUrl+ApiValues.GetUpcomingMatchesUrl);
            UpcomingMatchResponse = response;
            OnUpcomingMatchReceivedEvent(response);
            return response;
        }

        private void OnUpcomingMatchReceivedEvent(UpcomingMatchResponse response)
        {
            UpcomingMatchDefault = response;
            OnUpcomingMatchReceived?.Invoke(response);
        }

        [ContextMenu("Load upcoming list")]
        public void LoadUpcomingMatchList()
        {
            _ = GetUpcomingMatches();
        }
        
        
    }
}