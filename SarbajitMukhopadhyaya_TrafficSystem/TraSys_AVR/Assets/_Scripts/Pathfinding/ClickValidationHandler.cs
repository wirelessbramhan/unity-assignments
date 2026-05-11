using UnityEngine;

public class ClickValidationHandler : MonoBehaviour
{
    #region Input validation
    [SerializeField] bool _inputValid;
    private void OnMouseEnter()
    {
        _inputValid = true;
    }

    private void OnMouseExit()
    {
        _inputValid = false;
    }

    private void Update()
    {
        UnitSpawnHandler._validClick = _inputValid;
    }
    #endregion
}
