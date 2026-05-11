using System;
using UnityEngine;

namespace com.krafton.fantasysports.core
{
    public class StateManager : MonoBehaviour
    {
        public State[] States;
        
        [SerializeField] private State CurrentState;

        private void OnEnable()
        {
            foreach (var state in States)
            {
                state.SwitchStateEvent += SwitchToState;

            }
        }
        private void OnDisable()
        {
            foreach (var state in States)
            {
                state.SwitchStateEvent -= SwitchToState;
            }
        }

        private void SwitchToState(State state, ScriptableObject value)
        {
            CurrentState.OnExit();
            CurrentState = state;
            CurrentState.OnEnter();
            
        }
        private void Start()
        {
            States[0].OnEnter();
        }


    }
}
