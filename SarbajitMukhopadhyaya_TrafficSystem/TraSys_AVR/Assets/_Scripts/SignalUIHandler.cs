using UnityEngine;
using UnityEngine.UI;

public class SignalUIHandler : MonoBehaviour
{
    [SerializeField] private Image _redV, _greenV, _redH, _greenH;

    private void OnEnable()
    {
        SignalHandler.OnSignaHorizontalChanged += SignalHandler_OnSignaHorizontalChanged;
        SignalHandler.OnSignalVerticalChanged += SignalHandler_OnSignalVerticalChanged;
    }

    private void SignalHandler_OnSignalVerticalChanged(bool obj)
    {
        if (_redV && _greenV) 
        {
            if (obj)
            {
                _redV.enabled = true;
                _greenV.enabled = false;
            }

            else
            {
                _redV.enabled = false;
                _greenV.enabled = true;
            }
        }
    }

    private void SignalHandler_OnSignaHorizontalChanged(bool obj)
    {
        if (_redH && _greenH) 
        {
            if (obj)
            {
                _redH.enabled = true;
                _greenH.enabled = false;
            }

            else
            {
                _redH.enabled = false;
                _greenH.enabled = true;
            }
        }
    }
}
