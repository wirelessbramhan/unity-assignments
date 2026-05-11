using UnityEngine;
using ignt.sports.cricket.core;
using com.krafton.fantasysports.core;

namespace com.krafton.fantasysports.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("broadcasting on"), Space(2)]
        public BoolEventChannelSO LoginFadeChannel;
        public BoolEventChannelSO HomeFadeChannel, LeagueSelectFadeChannel, TeamCreateFadeChannel, TeamSelectFadeChannel, MyMatchesFadeChannel, ScoreboardFadeChaneel, LeaderboardFadeChannel;

        [Header("Data holders"), Space(2)]
        public DataHandlerSO GameData;

        void OnEnable()
        {
            GameStateManager.OnStateEnter += EnterView;
            GameStateManager.OnStateExit += ExitView;
        }

        void OnDisable()
        {
            GameStateManager.OnStateEnter += EnterView;
            GameStateManager.OnStateExit += ExitView;
        }

        private void Start()
        {
            SetAllViews(true);
        }

        private void SetAllViews(bool fade)
        {
            HomeFadeChannel.RaiseEvent(fade);
            LeagueSelectFadeChannel.RaiseEvent(fade);
            TeamCreateFadeChannel.RaiseEvent(fade);
            MyMatchesFadeChannel.RaiseEvent(fade);
            LeaderboardFadeChannel.RaiseEvent(fade);
        }

        private void EnterView(GState state)
        {
            switch(state)
            {
                case GState.login:
                SetUserData();
                LoginFadeChannel.RaiseEvent(false);
                break;
                
                case GState.home:
                HomeFadeChannel.RaiseEvent(false);
                
                break;
                case GState.leagueSelect:
                LoginFadeChannel.RaiseEvent(false);

                break;
                case GState.teamCreate:
                GameData.UserDataSO.ResetCredits();
                TeamCreateFadeChannel.RaiseEvent(false);
                
                break;
                case GState.userMatches:
                MyMatchesFadeChannel.RaiseEvent(false);

                break;
                case GState.leaderboard:
                LeaderboardFadeChannel.RaiseEvent(false);
                
                break;

                case GState.teamSelect:
                TeamSelectFadeChannel.RaiseEvent(false);
                break;
            }
        }

        private void ExitView(GState state)
        {
            switch(state)
            {
                case GState.login:
                LoginFadeChannel.RaiseEvent(true);
                
                break;
                case GState.home:
                HomeFadeChannel.RaiseEvent(true);
                
                break;
                case GState.leagueSelect:
                LeagueSelectFadeChannel.RaiseEvent(true);

                break;
                case GState.teamCreate:
                TeamCreateFadeChannel.RaiseEvent(true);
                
                break;
                case GState.userMatches:
                MyMatchesFadeChannel.RaiseEvent(true);

                //case GState.

                break;
                case GState.leaderboard:
                LeaderboardFadeChannel.RaiseEvent(true);
                
                break;
            }
        }

        private void SetUserData()
        {
            GameData.UserDataSO.StartSession(1000);
            Debug.Log("ID is : " + GameData.UserDataSO.UserID);
        }
    }
}
