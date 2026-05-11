using UnityEngine;

namespace ignt.sports.cricket.core
{
    [CreateAssetMenu (fileName = "ApiValues", menuName = "ScriptableObjects/ApiValues", order = 1)]
    public class ApiValues : ScriptableObject
    {
        public string ApiUrl;
        
        public string GetUpcomingMatchesUrl;
        
        public string GetLeagueListUrl;
    }
}