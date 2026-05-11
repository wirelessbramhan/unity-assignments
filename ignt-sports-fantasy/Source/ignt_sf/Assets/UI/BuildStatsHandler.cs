using ignt.sports.cricket.core;
using TMPro;
using UnityEngine;

namespace com.krafton.fantasysports
{
    public class BuildStatsHandler : MonoBehaviour
    {
        [SerializeField] private VariableSO<string> BuildNumberSO;
        [SerializeField] private TextMeshProUGUI versionText;

        void Update()
        {
            if (BuildNumberSO && versionText)
            {
                versionText.text = BuildNumberSO.Value;
            }
        }
    }
}
