using com.krafton.fantasysports.core;
using ignt.sports.cricket.UI;
using UnityEngine;

namespace com.krafton.fantasysports.UI
{
    public class MatchCardHandler : MonoBehaviour
    {
        public DataHandlerSO Data;

        public void SetData(MatchCardPrefab matchCard)
        {
            Data.CurrentMatch = matchCard.match;
        }
    }
}
