using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{

    public Transform player;
    private NavMeshAgent navMashAgent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navMashAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if(player != null)
        {
            navMashAgent.SetDestination(player.position);
        }
    }
}
