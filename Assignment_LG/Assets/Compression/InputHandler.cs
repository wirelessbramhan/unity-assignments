using System;
using System.Collections;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    [SerializeField] private ByteChannelSO _inputChannel;
    [SerializeField] private float _x, _y, _z, _moveSpeed = 1.0f, _multiplier = 10.0f;
    [SerializeField] private bool _shouldMove = false;

    //Multiplier cannot have negative values
    private void Awake()
    {
        if (_multiplier <= 0)
        {
            _multiplier = 10;
        }
    }

    // Optimization : Functions can be called inside the channel itself,
    // OR as input cannot go > 10 for 1 frame, can be added for successive frames,
    // OR interpolation can be added as MoveTowards to never lose movement even if values drop, might lose accuracy on reconnect
    void Update()
    {
        //Get Input
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _shouldMove = !_shouldMove;
        }

        // Y Axis will remain 0 for prototype scope, Input has to be normalized for <= 10 values
        _x = Input.GetAxisRaw("Horizontal");
        _z = Input.GetAxisRaw("Vertical");

        Vector3 move = new(_x , _y, _z);

        //bool check to pass input only to remote
        if (move != Vector3.zero)
        {
            if (_shouldMove)
            {
                transform.forward = move;
                transform.Translate(_moveSpeed * Time.deltaTime * move, Space.World);
            }

            StartCoroutine(ConvertValues(_x, _y, _z));
        }
        
    }

    /// <summary>
    /// Conversion to signed byte
    /// </summary>
    /// <param name="valueX">x Axis input</param>
    /// <param name="valueY">y Axis input</param>
    /// <param name="valueZ">z Axis input</param>
    /// <returns>Raises sbyte Event from Channel</returns>
    private IEnumerator ConvertValues(float valueX, float valueY, float valueZ)
    {
        //convert to int before sbyte to round up
        var x = Convert.ToSByte((int)(valueX * _multiplier));
        var y = Convert.ToSByte((int)(valueY * _multiplier));
        var z = Convert.ToSByte((int)(valueZ * _multiplier));
        yield return null;

        //print values with size * 8 for bits
        Debug.Log("(" + x + "," + y + "," + z + ")" + " | " + (sizeof(sbyte) * 8) + "bits");
        
        //Send inputs
        if (_inputChannel)
        {
            _inputChannel.RaiseEvent(x, y, z);
            _inputChannel.m_moveSpeed = _moveSpeed;
            _inputChannel.m_multiplier = 1 / _multiplier;
        }

        else
        {
            Debug.Log("sbyte channel unassigned");
        }
    }
}
