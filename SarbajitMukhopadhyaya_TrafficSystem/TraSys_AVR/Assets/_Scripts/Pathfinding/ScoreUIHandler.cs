using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreUIHandler : MonoBehaviour
{
    [SerializeField] private TextPopUp _redPop, _bluePop;
    [SerializeField] private List<Image> _positions;
    int _index = 0;
    private void OnEnable()
    {
        UnitSpawnHandler.OnUnitSpawned += OnUnitSpawn;
        UnitHandler.OnUnitKilled += OnUnitKilled;
    }

    private void OnDisable()
    {
        UnitSpawnHandler.OnUnitSpawned -= OnUnitSpawn;
        UnitHandler.OnUnitKilled -= OnUnitKilled;
    }

    private void Awake()
    {
        //reverses stack to push from bottom
        _positions.Reverse();
    }

    private void OnUnitSpawn(string obj, Team team)
    {
        switch (team)
        {
            case Team.Blue:
                ShowPopup(_bluePop, obj, obj + " spawned at point..");
                break;
            case Team.Red:
                ShowPopup(_redPop, obj, obj + " spawned at point..");
                break;
        }
    }

    private void OnUnitKilled(string enemyName, UnitHandler unit)
    {
        switch (unit.m_team) 
        {
            case Team.Blue:
                ShowPopup(_bluePop, "Blue", unit.name + " killed by " + enemyName);
                break;
            case Team.Red:
                ShowPopup(_redPop, "Red", unit.name + " killed by " + enemyName);
                break;
        }
    }

    private void ShowPopup(TextPopUp popup, string heading, string body)
    {
        _index++;
        int current = _index % _positions.Count;
        
        if (_positions[current].transform.childCount > 0)
        {
            var pop = _positions[current].transform.GetComponentInChildren<TextPopUp>();
            
            if (pop != null)
            {
                GameObject.Destroy(pop.gameObject);
            }
        }

        var p = Instantiate(popup, _positions[current].transform);
        p._heading.text = heading;
        p._body.text = body;
    }
}
