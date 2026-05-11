using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class VehicleSpawner : MonoBehaviour
{
    [SerializeField] private List<Vehicle> _vehicles = new List<Vehicle>();
    public static event Action OnVehicleSpawned;

    private void Awake()
    {
        _vehicles = GetComponentsInChildren<Vehicle>().ToList();
    }
    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            foreach (var vehicle in _vehicles)
            {
                OnVehicleSpawned?.Invoke();
            }
        }
    }
}
