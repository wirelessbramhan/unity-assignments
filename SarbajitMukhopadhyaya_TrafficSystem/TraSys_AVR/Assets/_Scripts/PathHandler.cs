using System;
using System.Collections.Generic;
using UnityEngine;

public class PathHandler : MonoBehaviour
{
    public List<WaypointPath> _paths = new();
    [SerializeField] private PathSO _holder;

    public static event Action<WaypointPath> OnWaypointPathFound;

    private void OnEnable()
    {
        VehicleSpawner.OnVehicleSpawned += OnVehicleSpawned;
    }

    private void OnDisable()
    {
        VehicleSpawner.OnVehicleSpawned -= OnVehicleSpawned;
    }

    private void OnVehicleSpawned()
    {
        OnWaypointPathFound?.Invoke(_paths[1]);
    }

    /// <summary>
    /// Saves Paths to SO for re-use
    /// </summary>
    [ContextMenu("Set Path")]
    private void SetPaths()
    {
        if (_holder)
        {
            _holder._paths = _paths;
        }
    }
}
