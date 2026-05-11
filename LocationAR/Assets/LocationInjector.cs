using Mapbox.Examples;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocationInjector : MonoBehaviour
{
    [SerializeField] PositionListSO _locs;
    private SpawnOnMap _spawn;
    private void Awake()
    {
        _spawn = GetComponent<SpawnOnMap>();
    }
    private void Start()
    {
        
    }

    public void Inject()
    {
        _spawn._locationStrings[0] = _locs.GetPosition(1);
    }
}
