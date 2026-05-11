using System;
using com.krafton.fantasysports.core;
using ignt.sports.cricket.core;
using UnityEngine;
using UnityEngine.UI;

namespace ignt.sports.cricket.network
{
    public class CaptainSelection : MonoBehaviour
    {
       public CaptainViceCaptainPrefab CaptainPrefab;
       public CreatedMatchSquad CreatedMatchSquad;
       public Transform CaptainRoster;
       public Button SaveButton;

       private void OnEnable()
       {
           InstantiateCaptain();
           CreatedMatchSquad.OnCaptainSelected += OnCaptainSelected;
           CreatedMatchSquad.OnViceCaptainSelected += OnViceCaptainSelected;
           CreatedMatchSquad.OnCaptainDeselected += OnCaptainDeSelected;
           CreatedMatchSquad.OnViceCaptainDeselected += OnViceCaptainDeSelected;
       }



       private void OnDisable()
       {
           CreatedMatchSquad.OnCaptainSelected -= OnCaptainSelected;
           CreatedMatchSquad.OnViceCaptainSelected -= OnViceCaptainSelected;
           CreatedMatchSquad.OnCaptainDeselected -= OnCaptainDeSelected;
           CreatedMatchSquad.OnViceCaptainDeselected -= OnViceCaptainDeSelected;
       }

       private void OnViceCaptainSelected(SquadList obj)
       {
           if (CreatedMatchSquad.Captain != null && CreatedMatchSquad.ViceCaptain != null)
           {
               SaveButton.interactable = true;
           }
           else
           {
               SaveButton.interactable = false;
           }
       }

       private void OnCaptainSelected(SquadList obj)
       {
           if (CreatedMatchSquad.Captain != null && CreatedMatchSquad.ViceCaptain != null)
           {
               SaveButton.interactable = true;
           }
           else
           {
               SaveButton.interactable = false;
           }
       }
       
       private void OnViceCaptainDeSelected(SquadList obj)
       {
           SaveButton.interactable = false;
       }

       private void OnCaptainDeSelected(SquadList obj)
       {
           SaveButton.interactable = false;
       }


       private void InstantiateCaptain()
       {
           foreach (Transform child in CaptainRoster) Destroy(child.gameObject);
           foreach (var player in CreatedMatchSquad.playerList)
           {
               var captainPrefab = Instantiate(CaptainPrefab, CaptainRoster);
               captainPrefab.Init(player);
           }
       }
    }
}
