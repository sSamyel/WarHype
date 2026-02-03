using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    Idle,
    WalkToBuilding,
    WalkToUnit,
    Attack
}

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyState _currentEnemyState;
    public int Health;
    private int _maxHealth;


    [SerializeField] private Building _targetBuilding;
    [SerializeField] private Unit _targetUnit;
    [SerializeField] private float _distanceToFollow = 7f;
    [SerializeField] private float _distanceToAttack = 1f;

    [SerializeField] private NavMeshAgent _navMeshAgent;

    [SerializeField] private float _attackPeriod = 1f;
    [SerializeField] private float _timer;

    [SerializeField] private GameObject _healthBarPrefab;
    private Healthbar _healthBar;

    private void Start()
    {
        SetState(EnemyState.WalkToBuilding);

        _maxHealth = Health;
        GameObject healthBar = Instantiate(_healthBarPrefab);
        _healthBar = healthBar.GetComponent<Healthbar>();
        _healthBar.Setup(transform);
    }

    private void Update()
    {
        if (_currentEnemyState == EnemyState.Idle)
        {
            FindClosetBuilding();
            if (_targetBuilding)
            {
                SetState(EnemyState.WalkToBuilding);
            }

            FindClosetUnit();
        }
        else if (_currentEnemyState == EnemyState.WalkToBuilding)
        {
            FindClosetUnit();
            if (_targetBuilding == null)
            {
                SetState(EnemyState.Idle);
            }
        }
        else if (_currentEnemyState == EnemyState.WalkToUnit)
        {
            if (_targetUnit)
            {
                _navMeshAgent.SetDestination(_targetUnit.transform.position);
                float distance = Vector3.Distance(transform.position, _targetUnit.transform.position);
                if (distance > _distanceToFollow)
                {
                    SetState(EnemyState.WalkToBuilding);
                }
                if (distance < _distanceToAttack)
                {
                    SetState(EnemyState.Attack);
                }
            }
            else
            {
                SetState(EnemyState.WalkToBuilding);
            }
        }
        else if (_currentEnemyState == EnemyState.Attack)
        {
            if (_targetUnit)
            {
                _navMeshAgent.SetDestination(_targetUnit.transform.position);

                float distance = Vector3.Distance(transform.position, _targetUnit.transform.position);
                if (distance > _distanceToAttack)
                {
                    SetState(EnemyState.WalkToUnit);
                }

                _timer += Time.deltaTime;
                if (_timer > _attackPeriod)
                {
                    _timer = 0;
                    _targetUnit.TakeDamage(1);
                }
            }
            else
            {
                SetState(EnemyState.WalkToBuilding);
            }
        }
    }

    public void SetState(EnemyState enemyState)
    {
        _currentEnemyState = enemyState;

        if (_currentEnemyState == EnemyState.Idle)
        {

        }
        else if (_currentEnemyState == EnemyState.WalkToBuilding)
        {
            FindClosetBuilding();
            if (_targetBuilding)
            {
                _navMeshAgent.SetDestination(_targetBuilding.transform.position);
            }
            else
            {
                SetState(EnemyState.Idle);
            }
        }
        else if (_currentEnemyState == EnemyState.WalkToUnit)
        {

        }
        else if (_currentEnemyState == EnemyState.Attack)
        {
            _timer = 0;
        }
    }

    public void FindClosetBuilding()
    {
        Building[] allBuilding = FindObjectsOfType<Building>();

        float minDistance = Mathf.Infinity;
        Building closestBuilding = null;

        for (int i = 0; i < allBuilding.Length; i++)
        {
            float distance = Vector3.Distance(transform.position, allBuilding[i].transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestBuilding = allBuilding[i];
            }
        }

        _targetBuilding = closestBuilding;
    }

    public void FindClosetUnit()
    {
        Unit[] allUnits = FindObjectsOfType<Unit>();

        float minDistance = Mathf.Infinity;
        Unit closestUnit = null;

        for (int i = 0; i < allUnits.Length; i++)
        {
            float distance = Vector3.Distance(transform.position, allUnits[i].transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestUnit = allUnits[i];
            }
        }
        if (minDistance < _distanceToFollow)
        {
            _targetUnit = closestUnit;
            SetState(EnemyState.WalkToUnit);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Handles.color = Color.red;
        Handles.DrawWireDisc(transform.position, Vector3.up, _distanceToAttack);
        Handles.color = Color.yellow;
        Handles.DrawWireDisc(transform.position, Vector3.up, _distanceToFollow);
    }
#endif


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
        if (_healthBar)
        {
            Destroy(_healthBar.gameObject);
        }
    }

}
