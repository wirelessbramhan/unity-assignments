using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudController : MonoBehaviour
{
    [SerializeField] private BackpackSO _backpack;
    [SerializeField] private TextMeshProUGUI _countText, _gunName;
    [SerializeField] private Image _ammoBar;

    private void Awake()
    {
        Setup();
    }

    private void OnValidate()
    {
        //Debug code
        Setup();
    }

    /// <summary>
    /// Sets up data from the backpack to inventory list
    /// </summary>
    private void Setup()
    {

        if (_backpack)
        {
            _backpack.AddWeapons();
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        var current = _backpack._current;
        _countText.text = _backpack.GetTotalAmmo(current.m_ammoType).ToString();
        _ammoBar.fillAmount = (float)current.m_currentAmmo / (float)current.m_clipSize;
        _gunName.text = current.name;

        Debug.Log(current.name + " has " + current.m_currentAmmo + " out of " + current.m_clipSize + " remaining.");
    }

    private void Update()
    {
        //Debug inputs to avoid creating another layer
        if (Input.GetMouseButtonDown(1))
        {
            _backpack.NextWeapon();
        }

        else if (Input.GetMouseButtonDown(0))
        {
            _backpack._current.Fire();
        }

        //Update UI needs to run every frame or on lateUpdate
        UpdateUI();
    }
}
