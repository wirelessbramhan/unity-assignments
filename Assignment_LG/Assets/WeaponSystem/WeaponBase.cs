using UnityEngine;

public enum AmmoType
{
    light,
    heavy,
    special
}

public enum GunType
{
    shotgun,
    sniper,
    assault,
    machinegun,
    sawed,
    pistol,
    machinepistol
}

public abstract class WeaponBase : MonoBehaviour
{
    new public string name;
    public int m_currentAmmo, m_clipSize;
    public AmmoType m_ammoType;

    private void Awake()
    {
        m_currentAmmo = m_clipSize;
    }

    public abstract void Fire();
}
