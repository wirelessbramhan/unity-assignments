using Mapbox.Unity.Utilities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class PositionListSO : ScriptableObject
{
    [SerializeField]
    [Geocode]
    private List<string> _positions;

    public void AddPosition(string position)
    {
        if(position != null || position != string.Empty)
            _positions.Add(position);
    }

    public string GetPosition(int index)
    {
        if(_positions.Count > 0)
            return _positions[index];

        else
            return null;
    }
}
