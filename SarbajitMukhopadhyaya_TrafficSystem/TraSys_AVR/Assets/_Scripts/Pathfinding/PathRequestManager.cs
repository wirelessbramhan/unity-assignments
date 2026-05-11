using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class PathRequestManager : MonoBehaviour {

	Queue<PathRequest> _pathRequestQueue = new Queue<PathRequest>();
	PathRequest _currentPathRequest;

	static PathRequestManager instance;
	Pathfinding _pathfinding;

	[SerializeField]
	bool _isProcessingPath;

	void Awake() {
		instance = this;
		_pathfinding = GetComponent<Pathfinding>();
	}

	public static void RequestPath(Vector3 pathStart, Vector3 pathEnd, Action<Vector3[], bool> callback) {
		PathRequest newRequest = new PathRequest(pathStart,pathEnd,callback);
		instance._pathRequestQueue.Enqueue(newRequest);
		instance.TryProcessNext();
	}

	void TryProcessNext() {
		if (!_isProcessingPath && _pathRequestQueue.Count > 0) {
			_currentPathRequest = _pathRequestQueue.Dequeue();
			_isProcessingPath = true;
			_pathfinding.StartFindPath(_currentPathRequest.pathStart, _currentPathRequest.pathEnd);
		}
	}

	public void FinishedProcessingPath(Vector3[] path, bool success) {
		_currentPathRequest.callback(path,success);
		_isProcessingPath = false;
		TryProcessNext();
	}

	struct PathRequest {
		public Vector3 pathStart;
		public Vector3 pathEnd;
		public Action<Vector3[], bool> callback;

		public PathRequest(Vector3 _start, Vector3 _end, Action<Vector3[], bool> _callback) {
			pathStart = _start;
			pathEnd = _end;
			callback = _callback;
		}

	}
}
