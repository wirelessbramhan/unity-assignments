using UnityEngine;

public class SwordHItHandler : MonoBehaviour
{
    public int m_damagePower;
    public Team m_team;
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<UnitHandler>(out var enemy))
        {
            if (enemy.m_team != m_team)
            {
                enemy.TakeDamage(m_damagePower, this.GetComponentInParent<UnitHandler>().gameObject.name);
            }
        }
    }
}
