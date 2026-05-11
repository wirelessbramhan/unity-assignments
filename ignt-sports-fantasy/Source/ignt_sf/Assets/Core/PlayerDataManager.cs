using UnityEngine;

namespace com.krafton.fantasysports.core
{
    public class PlayerDataManager : MonoBehaviour
    {
        public static PlayerDataManager Instance { get; private set; }
        
        public int CurrentMatchId { get; private set; }
        public int Credits { get; private set;}
        public int Coins { get; private set;}

        private void Awake()
        {
            // Singleton enforcement
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        public void AddCredits(int amount)
        {
            Credits += amount;
        }

        public void RemoveCredits(int amount)
        {
            Credits -= amount;
        }
        
        public void AddCoins(int amount)
        {
            Coins += amount;
        }
        public void RemoveCoins(int amount)
        {
            Coins -= amount;
        }
        public void ResetCredits()
        {
            Credits = 0;
        }
        public void ResetCoins()
        {
            Coins = 0;
        }
        public void ResetAll()
        {
            ResetCredits();
            ResetCoins();
        }

        public void SetMatchId(int matchId)
        {
            CurrentMatchId = matchId;
        }
        
        
    }
}
