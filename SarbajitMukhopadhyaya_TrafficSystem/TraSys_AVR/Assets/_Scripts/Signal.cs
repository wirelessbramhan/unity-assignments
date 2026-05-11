using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SignalType
{
    horizontal, vertical,
}

public class Signal : MonoBehaviour
{
    public bool stop;
    public SignalType type;

    private void OnEnable()
    {
        stop = true;
    }
}
