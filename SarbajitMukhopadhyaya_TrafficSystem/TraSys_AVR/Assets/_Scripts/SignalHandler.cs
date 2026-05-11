using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class SignalHandler : MonoBehaviour
{
    [SerializeField] private List<Signal> _signals = new List<Signal>();
    [SerializeField] private int _waitTime;
    private CancellationTokenSource _tokenSource;

    public static event Action<bool> OnSignalVerticalChanged;
    public static event Action<bool> OnSignaHorizontalChanged;
    private void OnEnable()
    {
        _tokenSource = new CancellationTokenSource();
    }
    private void Awake()
    {
        _signals.Clear();

        //Getting all Signals as children of this GO
        var signals = GetComponentsInChildren<Signal>();

        foreach (var signal in signals) 
        {
            _signals.Add(signal);
        }

        _tokenSource = new CancellationTokenSource();
    }

    private void Start()
    {
        OperateIntersection(_tokenSource.Token);
    }

    /// <summary>
    /// Changes Signal value and fires events for UI, based on Signal type
    /// </summary>
    /// <param name="type"></param>
    /// <param name="close"></param>
    private void OperateSignal(SignalType type, bool close)
    {
        for (int i = 0; i < _signals.Count; i++)
        {
            if (_signals[i].type == type)
            {
                _signals[i].stop = close;
            }
        }

        switch(type)
        {
            case SignalType.horizontal:
                OnSignaHorizontalChanged?.Invoke(close);
                break;
            case SignalType.vertical:
                OnSignalVerticalChanged?.Invoke(close);
                break;
        }
    }

    /// <summary>
    /// Async task to switch Signals with wait time
    /// </summary>
    /// <param name="token">Cancellation token incase task runs too long</param>
    private async void OperateIntersection(CancellationToken token)
    {
        if (token.IsCancellationRequested)
        {
            Debug.Log("Operate Task Cancelled");
            return;
        }

        else
        {
            OperateSignal(SignalType.horizontal, true);
            OperateSignal(SignalType.vertical, true);
            Debug.Log("all closed");
            await Task.Delay(1000 * _waitTime);

            OperateSignal(SignalType.horizontal, false);
            OperateSignal(SignalType.vertical, true);
            Debug.Log("horizontals open, verticals closed");
            await Task.Delay(1000 * _waitTime);

            OperateSignal(SignalType.vertical, false);
            OperateSignal(SignalType.horizontal, true);
            Debug.Log("verticals open, horizontals closed");
            await Task.Delay(1000 * _waitTime);

            OperateSignal(SignalType.horizontal, false);
            OperateSignal(SignalType.vertical, false);
            Debug.Log("all open");
            await Task.Delay(100);

            Debug.Log("Task complete", this);
        }
    }

    private void OnDisable()
    {
        _tokenSource.Cancel();
        _tokenSource?.Dispose();
    }
}
