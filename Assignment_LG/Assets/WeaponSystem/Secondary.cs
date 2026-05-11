public class Secondary : WeaponBase
{
    //Firing logic
    public override void Fire()
    {
        if (m_currentAmmo > 0)
        {
            m_currentAmmo--;
        }

        else
        {
            Reload();
        }
    }

    private void Reload()
    {
        //deduct clip size from total ammo count in backpack
    }
}
