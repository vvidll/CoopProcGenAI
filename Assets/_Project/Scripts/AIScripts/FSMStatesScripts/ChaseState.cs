using UnityEngine;

public class ChaseState : AIState
{
    public ChaseState(EnemyAI enemyAI) : base(enemyAI) { }

    public override void Enter()
    {
        agent.speed = ai.chaseSpeed;
        agent.isStopped = false;
    }

    public override void Tick()
    {
        
    }

    public override void Exit()
    {
        agent.isStopped = true;
    }
}
