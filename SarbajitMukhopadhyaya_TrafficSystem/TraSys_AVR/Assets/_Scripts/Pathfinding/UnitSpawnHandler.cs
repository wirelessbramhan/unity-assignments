using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitSpawnHandler : MonoBehaviour
{
    [SerializeField]
    private Unit _redUnit, _blueUnit;
    public static bool _validClick;
    
    private Camera _camera;
    List<Unit> _teamRed = new(), _teamBlue = new();
    int _redCount, _blueCount;

    public static event Action<string, Team> OnUnitSpawned;
    private void Awake()
    {
        _camera = Camera.main;
    }

    private void Update()
    {
        Spawnunits();
    }

    private void Spawnunits()
    {
        if (_camera != null)
        {
            if (_validClick)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    SpawnRedUnit();
                }

                else if (Input.GetMouseButtonDown(1))
                {
                    SpawnBlueUnit();
                }
            }
        }
    }

    private void SpawnRedUnit()
    {
        Vector3 pos = _camera.ScreenToWorldPoint(Input.mousePosition);
        pos.y = 0;

        var red = Instantiate(_redUnit, pos, Quaternion.identity);
        _redCount++;
        red.name = "Red" + _redCount;
        _teamRed.Add(red);


        if (_teamBlue.Count > 0)
        {
            red.m_target = _teamBlue[^1].transform;
        }

        if (_redCount == 1)
        {
            foreach (var blue in _teamBlue)
            {
                blue.m_target = red.transform;
            }
        }

        OnUnitSpawned?.Invoke(red.name, Team.Red);
    }

    private void SpawnBlueUnit() 
    {
        Vector3 pos = _camera.ScreenToWorldPoint(Input.mousePosition);
        pos.y = 0;

        var blue = Instantiate(_blueUnit, pos, Quaternion.identity);
        _blueCount++;
        blue.name = "Blue" + _blueCount;
        _teamBlue.Add(blue);

        if (_teamRed.Count > 0)
        {
            blue.m_target = _teamRed[^1].transform;
        }

        if (_blueCount == 1)
        {
            foreach (var red in _teamRed)
            {
                red.m_target = blue.transform;
            }
        }

        OnUnitSpawned?.Invoke(blue.name, Team.Blue);
    }
}
