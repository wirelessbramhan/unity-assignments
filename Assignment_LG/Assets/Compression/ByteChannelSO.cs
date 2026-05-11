using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Byte Channel", menuName = "Event Channels/sByte", order = 0)]
public class ByteChannelSO : ScriptableObject
{
    public event Action<sbyte, sbyte, sbyte> OnEventRaised;
    public float m_moveSpeed, m_multiplier;
    public void RaiseEvent(sbyte x, sbyte y, sbyte z)
    {
        OnEventRaised?.Invoke(x, y, z);
    }
}
