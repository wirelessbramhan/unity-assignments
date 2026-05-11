using System;
using UnityEngine;

namespace com.krafton.fantasysports.core
{
    [CreateAssetMenu(fileName = "State", menuName = "Scriptable objects/State")]
    public class State : ScriptableObject
    {
        public ScriptableObject stateData;
        public event Action<State,ScriptableObject> SwitchStateEvent;
        public event Action<State,ScriptableObject> EnterStateEvent;
        public event Action<State,ScriptableObject> UpdateStateEvent;
        public event Action<State,ScriptableObject> ExitStateEvent;
        
        public virtual void SwitchState()
        {
            SwitchStateEvent?.Invoke(this, stateData);
        }
        
        public virtual void OnEnter()
        {
            EnterStateEvent?.Invoke(this, stateData);
        }

        public virtual void OnUpdate()
        {
            UpdateStateEvent?.Invoke(this, stateData);
        }

        public virtual void OnExit()
        {
            ExitStateEvent?.Invoke(this, stateData);
        }
    
    }
    
}
