using System;
using UnityEngine;

namespace com.krafton.fantasysports.core
{
    [CreateAssetMenu(fileName = "Credits", menuName = "PlayerData/Credits")]
    public class Credits : ScriptableObject
    {
        public float value;
        
        public event Action<float> OnCreditsUpdated;

        public void AddCredits(float amount)
        {
            value += amount;
            OnCreditsUpdated?.Invoke(value);
        }
        
        public void RemoveCredits(float amount)
        {
            value -= amount;
            OnCreditsUpdated?.Invoke(value);
        }
        
        public void SetCredits(float amount)
        {
            value = amount;
            OnCreditsUpdated?.Invoke(value);
        }
        
        public void ResetCredits()
        {
            value = 100.0f;
            OnCreditsUpdated?.Invoke(value);
        }
    }
}