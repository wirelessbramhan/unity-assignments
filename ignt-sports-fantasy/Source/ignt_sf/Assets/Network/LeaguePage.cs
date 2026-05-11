using System;
using com.krafton.fantasysports.core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ignt.sports.cricket.network
{
    public class LeaguePage : MonoBehaviour
    
    {
        public Leagues league;
        
        public TextMeshProUGUI TeamAName;
        public TextMeshProUGUI TeamBName;
        public TextMeshProUGUI MatchDate;
        public TextMeshProUGUI MatchTime;

        public Button Leagues;
        public Button MyLeagues;
        public Button Teams;

        
        //temporary code for scrollview
        public GameObject LeagueScrollView;
        public GameObject MyLeaguesScrollView;
        public GameObject TeamsScrollView;
        
        public Image leagueImage;
        public Image myLeaguesImage;
        public Image teamsImage;

        public void Init()
        {
            TeamAName.text = league.teamAName;
            TeamBName.text = league.teamBName;
            MatchDate.text = league.matchStarDate;
            MatchTime.text = league.matchStartTime;
        }

        public void InitLeagues()
        {
            LeagueScrollView.SetActive(true);
            MyLeaguesScrollView.SetActive(false);
            TeamsScrollView.SetActive(false);
            
            leagueImage.enabled = true;
            myLeaguesImage.enabled = false;
            teamsImage.enabled = false;
        }

        public void InitMyLeagues()
        {
            LeagueScrollView.SetActive(false);
            MyLeaguesScrollView.SetActive(true);
            TeamsScrollView.SetActive(false);
            
            myLeaguesImage.enabled = true;
            teamsImage.enabled = false;
            leagueImage.enabled = false;
        }
        
        public void InitTeams()
        {
            LeagueScrollView.SetActive(false);
            MyLeaguesScrollView.SetActive(false);
            TeamsScrollView.SetActive(true);
            
            teamsImage.enabled = true;
            leagueImage.enabled = false;
            myLeaguesImage.enabled = false;
        }

        private void Awake()
        {
            Leagues.onClick.AddListener(InitLeagues);
            MyLeagues.onClick.AddListener(InitMyLeagues);
            Teams.onClick.AddListener(InitTeams);
            // Leagues.OnSelect(LeagueOnSelect());
            // MyLeagues.OnSelect(MyLeaguesOnSelect());
            // Teams.OnSelect(TeamsOnSelect());
            // Leagues.OnDeselect(OnLeagueDeselected());
            // MyLeagues.OnDeselect(OnMyLeaguesDeselected());
            // Teams.OnDeselect(OnTeamsDeselected());

        }
        
        private void OnDestroy()
        {
            Leagues.onClick.RemoveListener(Init);
            
            
        }

        private void OnEnable()
        {
            league.OnLeagueListReceived += Init;
        }
        
        private void OnDisable()
        {
            league.OnLeagueListReceived -= Init;
        }

        // public BaseEventData LeagueOnSelect()
        // {
        //     leagueImage.enabled = true;
        //     InitLeagues();
        //     return null;
        // }
        //
        // public BaseEventData MyLeaguesOnSelect()
        // {
        //     myLeaguesImage.enabled = true;
        //     InitMyLeagues();
        //     return null;
        // }
        //
        // public BaseEventData TeamsOnSelect()
        // {
        //     teamsImage.enabled = true;
        //     InitTeams();
        //     return null;
        // }
        //
        // public BaseEventData OnLeagueDeselected()
        // {
        //     leagueImage.enabled = false;
        //     return null;
        // }
        //
        // public BaseEventData OnMyLeaguesDeselected()
        // {
        //     myLeaguesImage.enabled = false;
        //     return null;
        // }
        //
        // public BaseEventData OnTeamsDeselected()
        // {
        //     teamsImage.enabled = false;
        //     return null;
        // }
    }
}
