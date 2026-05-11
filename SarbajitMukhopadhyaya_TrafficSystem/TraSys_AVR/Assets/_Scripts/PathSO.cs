using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct WaypointPath
{
    public string name;
    public List<Transform> _points;
}

[CreateAssetMenu(fileName = "new pathSO", menuName = "PathSO", order = 0)]
public class PathSO : ScriptableObject
{
    public List<WaypointPath> _paths;

    [ContextMenu("Get Path vectors")]
    public List<Vector3> GetPathPositions(WaypointPath path)
    {
        List<Vector3> positions = new List<Vector3>();

        foreach (var point in path._points)
        {
            for (int i = 0; i < path._points.Count; i++)
            {
                positions.Add(path._points[i].position);
            }
        }
        return positions;
    }
}
