using System;
using UnityEngine;

public class RemoteReceiver : MonoBehaviour
{
    [SerializeField] private ByteChannelSO _inputChannel;
    [SerializeField] private Vector3 _move;
    private void OnEnable()
    {
        _inputChannel.OnEventRaised += ReceiveValues; 
    }

    private void OnDisable()
    {
        _inputChannel.OnEventRaised -= ReceiveValues;
    }

    /// <summary>
    /// Converts sbyte values back to floats (Vector3)
    /// </summary>
    /// <param name="arg1">x Axis</param>
    /// <param name="arg2">y Axis</param>
    /// <param name="arg3">z Axis</param>
    private void ReceiveValues(sbyte arg1, sbyte arg2, sbyte arg3)
    {
        _move.x = Convert.ToSingle(arg1) * _inputChannel.m_multiplier;
        _move.y = Convert.ToSingle(arg2) * _inputChannel.m_multiplier;
        _move.z = Convert.ToSingle(arg3) * _inputChannel.m_multiplier;

        Movement(_move);
    }

    /// <summary>
    /// Moves the remote player object in sync
    /// </summary>
    /// <param name="input">constructed movenment Vector3</param>
    private void Movement(Vector3 input)
    {
        if (input != Vector3.zero)
        {
            transform.forward = input;
            transform.Translate(_inputChannel.m_moveSpeed * Time.deltaTime * input, Space.World);
        }
    }
}
