using Mapbox.Examples;
using Mapbox.Unity.Map;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasManager : MonoBehaviour
{
    [SerializeField] private AbstractMap _map;
    [SerializeField] private Slider _zoomSlider;
    [SerializeField] private Image _background;
    [SerializeField] private Button _invoke;
    [SerializeField] private GameObject _startPanel;
    [SerializeField] private PositionListSO _positionList;
    [SerializeField] private TextMeshProUGUI _previous;
    private void OnEnable()
    {
        LocationReactor.OnReached += EnableARButton;
    }

    private void OnDisable()
    {
        LocationReactor.OnReached -= EnableARButton;
    }

    private void EnableARButton()
    {
        _invoke.gameObject.SetActive(true);
    }

    private void Awake()
    {
        _previous.text = _positionList.GetPosition(0);
    }

    private void Start()
    {
        ChangeZoom();
        _invoke.gameObject.SetActive(false);
    }
    public void ChangeZoom()
    {
        _map.SetZoom(_zoomSlider.value);
        _map.UpdateMap();
    }

    public void HideCanvas()
    {
        _background.gameObject.SetActive(false);
    }
}
