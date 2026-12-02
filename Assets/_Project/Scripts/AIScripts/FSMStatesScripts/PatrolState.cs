public class PatrolState : AIState
{
    public int currentPointIndex = 0;

    public PatrolState(EnemyAI enemyAI) : base(enemyAI) { }

    public override void Enter()
    {
        agent.speed = ai.patrolSpeed; // set speed for patrol

        ai.ChangeAnimationPatrol(ai.patrolSpeed);

        agent.isStopped = false; // agent not stopped
    }

    public override void Tick()
    {

        if(!agent.pathPending && agent.remainingDistance < .5f)
            GoToNextPoint();

        if (ai.CanSeePlayer())
        {
            // change state to -> ChaseState
            ai.ChangeState(ai.chaseStateInstance);
        }
    }

    public override void Exit()
    {
        agent.isStopped = true; // agent is stopped
    }

    void GoToNextPoint() 
    {
        if (ai.patrolPoints.Length == 0) return;

        agent.destination = ai.patrolPoints[currentPointIndex].position;
        currentPointIndex = (currentPointIndex + 1) % ai.patrolPoints.Length;
    }
}
