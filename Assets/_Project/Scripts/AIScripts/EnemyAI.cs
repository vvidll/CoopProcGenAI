using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public NavMeshAgent agent;

    public Transform[] patrolPoints;
    public bool isFounded = false;

    public Animator enemyAnimator;

    [Header("Attack")]
    public float attackDistance = 1f;

    [Header("Settings")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public bool isCanSeePlayer = false;
    public float maxDistance = 10f;

    public PatrolState patrolStateInstance { get; private set; }
    public ChaseState chaseStateInstance { get; private set; }
    public AttackState attackStateInstance { get; private set; }

    public AIState currentState;

    private void OnValidate()
    {
        // add this script in Agent, if field equals null -> add NavMeshAgent in empty field 
        agent ??= GetComponent<NavMeshAgent>();
    }

    private void Awake()
    {
        patrolStateInstance = new PatrolState(this);
        chaseStateInstance = new ChaseState(this);
        attackStateInstance = new AttackState(this);

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Start()
    {
        ChangeState(patrolStateInstance);
    }

    private void Update()
    {
        currentState?.Tick();
    }

    public void ChangeState(AIState newState)
    {
        currentState?.Enter();
        currentState = newState;
        currentState?.Exit();
    }

    public bool CanSeePlayer() 
    {

        Vector3 toPlayer = player.position - transform.position;

        if (Physics.Raycast(transform.position, toPlayer, out RaycastHit hit, maxDistance)) 
        {
            if (hit.transform != player) return !isCanSeePlayer;

            else
                return isCanSeePlayer;
        }

        //Debug.Log("isCanSeePlayer: " + isCanSeePlayer);

        return isCanSeePlayer;

    }

    public void ChangeAnimationPatrol(float patrolSpeed) 
    {
        if(patrolSpeed == 0) enemyAnimator.SetFloat("Blend", 0f);

        if (patrolSpeed != 0) enemyAnimator.SetFloat("Blend", .25f);



    }

}
