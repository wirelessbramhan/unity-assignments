using com.krafton.fantasysports.core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.krafton.fantasysports.UI
{
    public class LeagueCardPrefab : MonoBehaviour
    {
        public LeagueList league;

        public int league_id;
        public TextMeshProUGUI prize_pool;
        public TextMeshProUGUI entry_fee;
        public TextMeshProUGUI team_limit;
        public TextMeshProUGUI teams_joined;
        public int prize_distribution_A;
        public int prize_distribution_B;
        public int prize_distribution_C;
        public int prize_distribution_D;


        public void Init()
        {
            //league_id.text = league.league_id.ToString();
            prize_pool.text = league.prize_pool.ToString();
            entry_fee.text = league.entry_fee.ToString();
            team_limit.text = league.user_team_count + "/" + league.team_limit;
            //user_team_count.text = league.user_team_count.ToString();
            teams_joined.text = league.teams_joined.ToString();
            prize_distribution_A = league.prize_distribution.A;
            prize_distribution_B = league.prize_distribution.B;
            prize_distribution_C = league.prize_distribution.C;
            prize_distribution_D = league.prize_distribution.D;
        }
    }
}
