using UnityEngine;
using System.Collections;

public enum Type
{
    Heaviest,
    Heavy,
    Medium,
    Light,
    Lightest
}

public class Unit : MonoBehaviour 
{
	public Transform m_target;
	public bool _brake = false;
	[SerializeField]
	private float _minDistance = 1.0f, _maxSpeed = 10.0f, _brakeSensitivity = 10.0f;
	[SerializeField]
	private bool _shouldLook = false, _drawPath = false;
    public Type vehicleType;

    Vector3[] _path; 
	int _targetIndex;
	Vector3 _current;
    [SerializeField]
	UnitHandler _handler;
	bool _shouldMove;
    [SerializeField]
	float _timer, _speed;
    private void Awake()
    {
		if (TryGetComponent<UnitHandler>(out _handler))
		{
			_handler.Move(0);
		}

		_timer = 0;
    }
    void Update() {

		if (!m_target)
		{
			return;
		}

		else
		{
            if (Vector3.Distance(m_target.position, this.transform.position) > _minDistance)
            {
                _timer += Time.deltaTime;
                _shouldMove = true;
                //Debug.Log(Vector3.Distance(m_target.position, this.transform.position), this);
                
                //null checking Handler for animation if any and stats
                if (_handler)
				{
                    _handler.Move(_timer);
                }
            }

            else
            {
                Debug.Log(name + " reached");
				
                //null checking Handler for animation if any and stats
				if (_handler)
				{
                    _handler.Attack();
                    _handler.Move(0);
                }

                _timer = 0;
                _shouldMove = false;
            }

            if (_timer > 1 && m_target)
            {
                PathRequestManager.RequestPath(transform.position, m_target.position, OnPathFound);
                _timer = 0;
            }

			if (_shouldLook && m_target)
			{
                transform.LookAt(_current, Vector3.up);
            }
        }

        if (!_brake)
        {
            _speed = Mathf.MoveTowards(_speed, _maxSpeed, Time.deltaTime);

        }

        else
        {
            _speed = Mathf.MoveTowards(_speed, 0, _brakeSensitivity * Time.deltaTime);
        }

        if (!_shouldMove)
        {
            Destroy(this.gameObject, 0.1f);
        }
    }

	/// <summary>
	/// Boolean check to avoid allocating new paths unnnecessarily
	/// </summary>
	/// <param name="newPath">least distant path</param>
	/// <param name="pathSuccessful">is better path found</param>
	public void OnPathFound(Vector3[] newPath, bool pathSuccessful) {
		if (pathSuccessful) {
			_path = newPath;
			_targetIndex = 0;
			StopCoroutine("FollowPath");
			StartCoroutine("FollowPath");
		}
	}

	/// <summary>
	/// Makes units follow path according to A* algo
	/// </summary>
	/// <returns> null </returns>
	IEnumerator FollowPath() 
    {
		if (_path.Length > 0)
		{
            _current = _path[0];
        }

		while (_current != null) {
			
			if (transform.position == _current) {
				_targetIndex ++;
				if (_targetIndex >= _path.Length) {
					yield break;
				}
				_current = _path[_targetIndex];
			}

			if (_shouldMove)
			{
                transform.position = Vector3.MoveTowards(transform.position, _current, _speed * Time.deltaTime);
            }

            yield return null;
        }
	}

	/// <summary>
	/// Draws a gizmo line waypoints to target position for editor views
	/// </summary>
	public void OnDrawGizmos() {

		if (_drawPath)
		{
            if (_path != null && _path.Length > 0)
            {

                for (int i = _targetIndex; i < _path.Length; i++)
                {
                    Gizmos.color = Color.black;
                    Gizmos.DrawCube(_path[i], Vector3.one);

                    if (i == _targetIndex)
                    {
                        Gizmos.DrawLine(transform.position, _path[i]);
                    }
                    else
                    {
                        Gizmos.DrawLine(_path[i - 1], _path[i]);
                    }
                }
            }
        }
	}
}
