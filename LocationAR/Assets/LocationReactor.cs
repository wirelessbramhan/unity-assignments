using System;
using UnityEngine;
using UnityEngine.Events;

public class LocationReactor : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 2.0f;
    [SerializeField] private Vector3 _offset = new Vector3(0, 0.04f, 0);
    [SerializeField] private Transform _visual;
    public static event Action OnReached;
    Collider _collider;
    float timer = 0;
    bool _inContact = false;

    private void Awake()
    {
        _collider = GetComponent<Collider>();
        _collider.enabled = false;
    }
    // Start is called before the first frame update
    void Start()
    {
        _visual.localPosition += _offset;
    }

    // Update is called once per frame
    void Update()
    {
        _visual.Rotate(Vector3.up, 60 * _moveSpeed * Time.deltaTime);

        timer += Time.deltaTime;

        if (timer > 3)
        {
            _collider.enabled = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        _inContact = true;
        OnReached?.Invoke();
    }
    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.TryGetComponent<Player>(out var player))
        {
            player._hasReached = true;
            this.gameObject.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        _inContact = false;
    }
}
