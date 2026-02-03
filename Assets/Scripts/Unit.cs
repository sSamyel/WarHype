using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Unit : SelectableObject
{
    [SerializeField] private NavMeshAgent NavMeshAgent;

    public int Price;
    public int Health;
    private int _maxHealth;

    [SerializeField] private GameObject _healthBarPrefab;
    private Healthbar _healthBar;

    public override void Start()
    {
        base.Start();
        _maxHealth = Health;
        GameObject healthBar = Instantiate(_healthBarPrefab);
        _healthBar = healthBar.GetComponent<Healthbar>();
        _healthBar.Setup(transform);
    }

    public override void WhenClickOnGround(Vector3 point)
    {
        base.WhenClickOnGround(point);

        NavMeshAgent.SetDestination(point);
    }

    public void TakeDamage(int damageValue)
    {
        Health -= damageValue;
        _healthBar.SetHealth(Health, _maxHealth);
        if (Health <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        FindObjectOfType<Managment>().Unselect(this);
        if (_healthBar)
        {
            Destroy(_healthBar.gameObject);
        }
    }
}
