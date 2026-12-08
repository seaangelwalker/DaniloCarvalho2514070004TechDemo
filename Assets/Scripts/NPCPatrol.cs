using UnityEngine;
using UnityEngine.AI;

public class NPCPatrol : MonoBehaviour
{
    public float patrolRadius = 15f;
    public float waitTime = 2f;

    private NavMeshAgent agent;
    private Vector3 startPosition;
    private float waitTimer;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        startPosition = transform.position;
        MoveToRandomPoint();
    }

    // Update is called once per frame
    void Update()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer > waitTime)
            {
                MoveToRandomPoint();
                waitTime = 0f;
            }
        }
    }

    void MoveToRandomPoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * patrolRadius + startPosition;

        if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, patrolRadius, NavMesh.AllAreas)) 
        {
            agent.SetDestination(hit.position);
        }
    }
}
