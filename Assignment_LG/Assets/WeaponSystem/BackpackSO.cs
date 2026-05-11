using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct Ammo
{
    public string name;
    public AmmoType m_ammoType;
    public int m_amount;
}

[CreateAssetMenu]
public class BackpackSO : ScriptableObject
{
    public List<Ammo> m_ammoList = new();

    public Primary[] m_primaries = new Primary[2];
    public Secondary m_secondary;

    private List<WeaponBase> _equippedWeapons = new();
    public WeaponBase _current;
    private int _index = 0;
    public int GetTotalAmmo(AmmoType ammoType)
    {
        int count = -1;

        foreach (var ammo in m_ammoList)
        {
            if (ammoType == ammo.m_ammoType)
            {
                count = ammo.m_amount;
            }
        }

        return count;
    }

    [ContextMenu("Add Weapons")]
    public void AddWeapons()
    {
        _equippedWeapons.Clear();

        foreach (var weapon in m_primaries)
        {
            _equippedWeapons.Add(weapon);
        }

        _equippedWeapons.Add(m_secondary);

        SetCurrentWeapon();
    }

    [ContextMenu("Get next")]
    public void NextWeapon()
    {
        _index++;
        SetCurrentWeapon();
    }

    public void SetCurrentWeapon()
    {
        var index = _index % _equippedWeapons.Count;
        _current = _equippedWeapons[index];
    }
}
