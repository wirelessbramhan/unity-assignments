using ignt.sports.cricket.core;
using UnityEngine;

namespace com.krafton.fantasysports.core
{
    [CreateAssetMenu(fileName = "MatchSquad", menuName = "Network/Data Holder/Match Squad")]
    public class MatchSquadSO : ScriptableObject
    {
        public TextAsset MatchSquadJson;
        public MatchSquadResponse MatchSquadResponse;
        
        [ContextMenu("Initialize")]
        public void Initialize()
        {
            MatchSquadResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<MatchSquadResponse>(MatchSquadJson.text);
        }
    }
}