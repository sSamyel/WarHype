using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public enum UnitState
{
    Idle,
    WalkToPoint,
    WalkToEnemy,
    Attack
}

public class Knight : Unit
{
    [SerializeField] private UnitState _currentUnitState;

    [SerializeField] private Building _targetPoint;
    [SerializeField] private Enemy _targetEnemy;
    [SerializeField] private float _distanceToFollow = 7f;
    [SerializeField] private float _distanceToAttack = 1f;

    [SerializeField] private float _attackPeriod = 1f;
    [SerializeField] private float _timer;

    [SerializeField] private NavMeshAgent _navMeshAgent;

    public override void Start()
    {
        base.Start();
        SetState(UnitState.WalkToPoint);
    }

    private void Update()
    {
        if (_currentUnitState == UnitState.Idle)
        {
            FindClosetEnemy();
        }
        else if (_currentUnitState == UnitState.WalkToPoint)
        {
            FindClosetEnemy();

        }
        else if (_currentUnitState == UnitState.WalkToPoint)
        {
            if (_targetEnemy)
            {
                _navMeshAgent.SetDestination(_targetEnemy.transform.position);

                float distance = Vector3.Distance(transform.position, _targetEnemy.transform.position);
                if (distance > _distanceToFollow)
                {
                    SetState(UnitState.WalkToPoint);
                }
                if (distance < _distanceToAttack)
                {
                    SetState(UnitState.Attack);
                }
            }
            else
            {
                SetState(UnitState.WalkToPoint);
            }
        }
        else if (_currentUnitState == UnitState.Attack)
        {
            if (_targetEnemy)
            {
                _navMeshAgent.SetDestination(_targetEnemy.transform.position);

                float distance = Vector3.Distance(transform.position, _targetEnemy.transform.position);
                if (distance > _distanceToAttack)
                {
                    SetState(UnitState.WalkToEnemy);
                }

                _timer += Time.deltaTime;
                if (_timer > _attackPeriod)
                {
                    _timer = 0;
                    _targetEnemy.TakeDamage(1);
                }
            }
            else
            {
                SetState(UnitState.WalkToPoint);
            }
        }
    }

    public void SetState(UnitState unitState)
    {
        _currentUnitState = unitState;

        if (_currentUnitState == UnitState.Idle)
        {

        }
        else if (_currentUnitState == UnitState.WalkToPoint)
        {

        }
        else if (_currentUnitState == UnitState.WalkToEnemy)
        {

        }
        else if (_currentUnitState == UnitState.Attack)
        {
            _timer = 0;
        }
    }


    public void FindClosetEnemy()
    {
        Enemy[] allEnemies = FindObjectsOfType<Enemy>();

        float minDistance = Mathf.Infinity;
        Enemy closestEnemy = null;

        for (int i = 0; i < allEnemies.Length; i++)
        {
            float distance = Vector3.Distance(transform.position, allEnemies[i].transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestEnemy = allEnemies[i];
            }
        }
        if (minDistance < _distanceToFollow)
        {
            _targetEnemy = closestEnemy;
            SetState(UnitState.WalkToEnemy);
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
}
