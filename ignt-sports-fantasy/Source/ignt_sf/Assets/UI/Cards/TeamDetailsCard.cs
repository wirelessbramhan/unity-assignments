using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.krafton.fantasysports.UI
{
    public class TeamDetailsCard : MonoBehaviour
    {
        [SerializeField] private Image TeamAIcon, TeamBIcon;
        [SerializeField] private TextMeshProUGUI TeamNameA, TeamNameB, StatusText, ScoreTeamA, ScoreTeamB;
    }
}
