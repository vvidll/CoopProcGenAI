using UnityEngine;
using UnityEngine.AI;

public abstract class AIState
{
    protected EnemyAI ai;
    protected Transform player;
    protected NavMeshAgent agent;

    public AIState(EnemyAI enemyAI) 
    {
        ai = enemyAI;
        player = enemyAI.player;
        agent = enemyAI.agent;
    }

    /// <summary>
    /// FSM standart (initialization enter in state)
    /// </summary>
    public virtual void Enter() { }
    /// <summary>
    /// FSM standart (every frame)
    /// </summary>
    public virtual void Tick() { }
    /// <summary>
    /// FSM standart (initialization exit from state)
    /// </summary>
    public virtual void Exit() { }
}
