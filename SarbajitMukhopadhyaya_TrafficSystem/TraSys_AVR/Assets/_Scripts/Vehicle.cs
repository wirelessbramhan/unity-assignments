using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum VehicleType
{
    lightest,
    light,
    medium,
    heavy,
    heaviest
}

[RequireComponent(typeof(NavMeshAgent))]
public abstract class Vehicle : MonoBehaviour
{
    [Header("Base Variables")]
    [Space(5)]
    private NavMeshAgent _agent;
    [SerializeField] private List<Transform> _waypoints;
    [SerializeField] protected VehicleType type;
    [SerializeField] private int pathIndex;
    private int _currentIndex = 0;

    private void Awake()
    {
        //Prototype method to get Transform list directly from Handler
        var handler = FindFirstObjectByType<PathHandler>();
        _waypoints = handler._paths[pathIndex % handler._paths.Count]._points;

        SetupAgent();
    }

    private void Start()
    {
        SetFirstDestination();
    }

    #region Collision and Rayacst

    /// <summary>
    /// Checks for obstruction by another vehicle by raycasting forward
    /// </summary>
    private void FixedUpdate()
    {
        Ray ray = new(transform.position, transform.forward);

        if (Physics.Raycast(ray, out var hitInfo, 5.0f))
        {
            if (hitInfo.collider.gameObject.TryGetComponent<Vehicle>(out var otherVehicle))
            {
                _agent.isStopped = true;
            }

            else
            {
                _agent.isStopped = false;
            }
        }

        else
        {
            _agent.isStopped = false;
        }
    }
    #endregion

    #region Navigation

    /// <summary>
    /// Makes the agent follow a predefined path
    /// </summary>
    /// <param name="index">index of current vector destination</param>
    private void FollowPath(int index)
    {
        if (index == _waypoints.Count || _waypoints[index] is null)
        {
            Despawn();
            return;
        }

        else
        {
            _agent.SetDestination(_waypoints[index].position);
        }
    }

    /// <summary>
    /// Used to make sure the GO is on the NavMesh.
    /// </summary>
    private void PlaceVehicle()
    {
        //check for closest surface
        NavMeshHit closestHit;

        if (NavMesh.SamplePosition(gameObject.transform.position, out closestHit, 500f, NavMesh.AllAreas))
            gameObject.transform.position = closestHit.position;
        else
            Debug.LogError("Could not find position on NavMesh!");

        //add NavmeshAgent after placing
        if (_agent is null)
        {
            _agent = gameObject.AddComponent<NavMeshAgent>();
        }
    }

    /// <summary>
    /// Sets the first destination for navigation to start
    /// </summary>
    private void SetFirstDestination()
    {
        if (_waypoints.Count > 1 && !(_waypoints[0] is null))
        {
            _currentIndex = 0;
            _agent.SetDestination(_waypoints[_currentIndex].position);
        }

        else
        {
            Debug.LogError("Please assign atleast 2 waypoints");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("waypoint") && !_agent.isStopped)
        {
            _currentIndex++;

            FollowPath(_currentIndex);
        }

        else if (other.gameObject.CompareTag("signal"))
        {
            if (other.TryGetComponent<Signal>(out var signal))
            {
                _agent.isStopped = signal.stop;
                //Debug.Log(gameObject.name + " stopped is " + _agent.isStopped);
            }
        }
    }

    /// <summary>
    /// Re-enables movement on Signal Change
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("signal"))
        {
            if (other.TryGetComponent<Signal>(out var signal))
            {
                _agent.isStopped = signal.stop;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("signal"))
        {
            if (other.TryGetComponent<Signal>(out var signal))
            {
                _agent.isStopped = signal.stop;
            }
        }

        FollowPath(_currentIndex);
    }

    #endregion

    #region Lifecycle and types

    /// <summary>
    /// Despawns object on Destination reached
    /// </summary>
    public virtual void Despawn()
    {
        _agent.isStopped = true;
        Debug.Log(name + " path end reached", this);
        Destroy(this.gameObject, 0.5f);
    }

    /// <summary>
    /// Sets agent attributes according to defined enum values
    /// </summary>
    /// <param name="type">weight class of vehicle</param>
    protected void SetType(VehicleType type)
    {
        switch (type) 
        {
            case VehicleType.lightest:
                _agent.speed = 10;
                _agent.acceleration = 10;
                _agent.angularSpeed = 120;
                break;
            case VehicleType.light:
                _agent.speed = 7.5f;
                _agent.acceleration = 5f;
                _agent.angularSpeed = 90;
                break;
            case VehicleType.medium:
                _agent.speed = 5f;
                _agent.acceleration = 5f;
                _agent.angularSpeed = 75;
                break;
            case VehicleType.heavy:
                _agent.speed = 3;
                _agent.acceleration = 2.5f;
                _agent.angularSpeed = 60;
                break;
            case VehicleType.heaviest:
                _agent.speed = 2f;
                _agent.acceleration = 1f;
                _agent.angularSpeed = 45;
                break;
        }
    }

    /// <summary>
    /// Sets up Navmesh agent postion and attributes by Vehicle Type enum
    /// </summary>
    private void SetupAgent()
    {
        _agent = GetComponent<NavMeshAgent>();
        PlaceVehicle();
        SetType(type);
    }

    #endregion

    private void Update()
    {
        //setting Audio horn FX to play when stopped
        if (TryGetComponent<VehicleHandler>(out var handler))
        {
            handler._moving = !_agent.isStopped;
        }
    }
}
