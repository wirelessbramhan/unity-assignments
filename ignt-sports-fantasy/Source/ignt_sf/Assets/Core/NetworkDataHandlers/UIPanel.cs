using System;
using DG.Tweening;
using UnityEngine;

namespace com.krafton.fantasysports.core
{
    public class UIPanel : MonoBehaviour
    {
        public State State;
        public GameObject Panel;


        private void Awake()
        {
            //Panel = gameObject;
            State.EnterStateEvent += OnStateEnter;
            State.ExitStateEvent += OnStateExit;
            //Panel.SetActive(false);

        }
        

        private void OnDestroy()
        {

            State.EnterStateEvent -= OnStateEnter;
            State.ExitStateEvent -= OnStateExit;

        }
       
        private void OnStateEnter(State state, ScriptableObject value)
        {
            Panel.SetActive(true);
            ToggleScreen(0.5f, false);
        }
        
        private void OnStateExit(State state, ScriptableObject value)
        {
            ToggleScreen(0.5f, true);
        }
        
        private void ToggleScreen(float duration, bool hide)
        {
            if (TryGetComponent<RectTransform>(out var rect))
            {
                if (hide)
                {
                    rect.DOLocalMoveX(-1080, duration, true)
                        .OnComplete(() =>Panel.SetActive(false));

                }

                else
                {
                    rect.DOLocalMoveX(0, duration, true);
                }
            }
        }

    }
}
