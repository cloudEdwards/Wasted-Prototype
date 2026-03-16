using UnityEngine;
using UnityEngine.AI;

public class ZombieAI : MonoBehaviour
{
    public Transform player;
    public float detectionRange = 15f;
    public float attackRange = 2f;
    public float runSpeed = 4f;
    public float walkSpeed = 1.5f;

    private NavMeshAgent agent;
    private Animator animator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!player) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            agent.isStopped = true;
            animator.SetBool("IsAttacking", true);
            animator.SetBool("IsRunning", false);
            animator.SetBool("IsWalking", false);
        }
        else
        {
            agent.isStopped = false;
            animator.SetBool("IsAttacking", false);

            if (distance <= detectionRange)
            {
                agent.speed = runSpeed;
                animator.SetBool("IsRunning", true);
                animator.SetBool("IsWalking", false);
            }
            else
            {
                agent.speed = walkSpeed;
                animator.SetBool("IsRunning", false);
                animator.SetBool("IsWalking", true);
            }

            agent.SetDestination(player.position);
        }
    }
}
