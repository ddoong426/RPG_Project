using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombiePatrolState : EnemyState
{
    Enemy_Zombie enemy;

    public ZombiePatrolState(Enemy _enemybase, EnemyStateMachine _stateMachine, string _animName, Enemy_Zombie _enemy) : base(_enemybase, _stateMachine, _animName)
    {
        this.enemy = _enemy;
    }

    /// <summary>
    /// 정찰 중에 Target을 발견하면 Target을 추적하고, Target을 놓치면 다시 정찰하는 상태 구현 코드
    /// </summary>
    public virtual void Enter()
    {
        base.Enter();

        if (enemy.targetWayPoint = null)
        {
            enemy.FindnextWayPoint();
        }

        if (enemy.targetWayPoint = null)
        {

        }
    }

    public virtual void Exit()
    {
        base.Exit();
    }

    public virtual void Update()
    {
        base.Update();

        Transform target = enemy.SearchTarget();

        if (target)
        {
            if(enemy.IsAvailableAttack)
            {
                stateMachine.ChangeState(enemy.attackState);
            }
            else
            {
                stateMachine.ChangeState(enemy.moveState);
            }
        }
        else
        {
            if (!enemy.CheckRemainDistance())
            {
                Transform nextDestination = enemy.FindnextWayPoint();
                enemy.agent.SetDestination(nextDestination.position);
                stateMachine.ChangeState(enemy.IdleState);  // 목적지 도착마다 Idle 대기 상태 구현
            }
        }
    }
}
