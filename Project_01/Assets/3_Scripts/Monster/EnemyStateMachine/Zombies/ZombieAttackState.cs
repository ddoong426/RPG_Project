using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieAttackState : EnemyState
{
    Enemy_Zombie enemy;
    public ZombieAttackState(Enemy _enemybase, EnemyStateMachine _stateMachine, string _animName, Enemy_Zombie _enemy) : base(_enemybase, _stateMachine, _animName)
    {
        this.enemy = _enemy;
    }

    public virtual void Enter() // 공격 상태로 진입
    {
        base.Enter();
        Debug.Log("공격 상태 진입");
        if (!enemy.IsAvailableAttack)
        {
            enemy.stateMachine.ChangeState(enemy.IdleState);
        }

        stateTimer = enemy.idleTime;
    }

    public virtual void Exit()
    {
        base.Exit();
        Debug.Log("공격 상태 종료");
    }

    public virtual void Update()
    {
        base.Update();
    }
}
