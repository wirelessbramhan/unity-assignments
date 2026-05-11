using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _groundPrefab;
    [SerializeField] private Vector2 _gridSize;
    [SerializeField] private bool _spawned = false;
    private void Start()
    {
        if (_spawned is false)
        {
            SpawnGrid();
        }
    }

    /// <summary>
    /// Spawn World Grid from Tile
    /// </summary>
    [ContextMenu("Spawn Grid")]
    private void SpawnGrid()
    {
        if (_groundPrefab is null)
        {
            Debug.Log("Ground prefab not assigned", this);
            return;
        }

        else
        {
            for (int i = 0; i < _gridSize.x; i++)
            {
                for (int j = 0; j < _gridSize.y; j++)
                {
                    var g = Instantiate(_groundPrefab, new Vector3(i, 0, j), Quaternion.identity, this.transform);
                    g.SetActive(true);
                    g.name = "Road Tile" + (i + j);
                }
            }
        }

        _spawned = true;
    }
}
