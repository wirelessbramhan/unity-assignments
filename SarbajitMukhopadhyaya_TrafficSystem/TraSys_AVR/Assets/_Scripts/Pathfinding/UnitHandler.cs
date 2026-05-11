using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum Team
{
    Red,
    Blue
}

public class UnitHandler : MonoBehaviour
{
    [Header("Required references")]
    [Space(5)]
    [SerializeField]
    private Animator _animator;
    [SerializeField]
    private Image _healthBar;
    [SerializeField]
    private TextMeshProUGUI _healthText;
    [SerializeField]
    private SwordHItHandler _sword;
    public Team m_team;

    [Header("Unit Stats")]
    [Space(5)]
    [SerializeField]
    private int _maxHealth = 100, _currentHealth, _damagePower = 10;
    [SerializeField, Tooltip("in seconds")]
    private float _attackWaitTime;
    float _timer;
    bool _dying;
    string _enemy;

    public static event Action<string, UnitHandler> OnUnitKilled;

    private void Awake()
    {
        _currentHealth = _maxHealth;
        _sword.m_team = m_team;
        _sword.m_damagePower = _damagePower;
    }
    public void TakeDamage(int damage, string enemy)
    {
        _currentHealth -= damage;
        _enemy = enemy;

        _animator.ResetTrigger("takeDamage");
        _animator.SetTrigger("takeDamage");
    }

    private void Update()
    {
        if (_currentHealth > 0)
        {
            if (_healthText && _healthBar)
            {
                _healthText.text = _currentHealth.ToString();

                _healthBar.fillAmount = (float)_currentHealth / (float)_maxHealth;
            }
        }

        else 
        {
            _dying = true;
            Die();
        }
    }

    public void Move(float speed)
    {
        _animator.SetFloat("speed", speed);
    }

    public void Attack()
    {
        _timer += Time.deltaTime;
        _animator.ResetTrigger("attack");

        if (_timer > _attackWaitTime) 
        {
            _animator.SetTrigger("attack");
            _timer = 0;
        }
    }

    public void Die()
    {
        if (_dying)
        {
            _animator.SetBool("die", true);

            _animator.ResetTrigger("attack");
            _animator.ResetTrigger("takeDamage");
            _dying = false;
        }

        Destroy(this.gameObject, 1.0f);
    }

    private void OnDestroy()
    {
        OnUnitKilled?.Invoke(_enemy, this);
    }
}
