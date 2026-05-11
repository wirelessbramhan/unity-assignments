using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Player : MonoBehaviour
{
    public bool _hasReached = false;
    [SerializeField] private TextMeshProUGUI _debug;
    
    private void Start()
    {
        
    }
    private void LateUpdate()
    {
        if (_hasReached)
        {
            _debug.text = "Player Reached";
        }
    }
}
