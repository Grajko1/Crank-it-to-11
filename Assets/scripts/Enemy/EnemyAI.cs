using System;
using System.Collections;
using System.IO.Pipes;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations;

public class EnemyAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform player;
    public LayerMask whatIsGround, whatIsPlayer;

    public float timeBetweenAttacks;
    public float attackWindup = 0.5f;
    public float staggerDuration = 1.5f;
    public int attackDamage = 1;
    bool alreadyAttacked;
    bool isStaggered;
    Coroutine attackRoutine;

    public float attackRange;
    public bool playerInAttackRange;

    EnemyHealth enemyHealth;
    Animator anim;

    PlayerParry playerParry;
    PlayerHealth playerHealth;

    public bool IsStaggered => isStaggered;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        anim = GetComponentInChildren<Animator>();
        
        player = GameObject.Find("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        playerParry = player.GetComponent<PlayerParry>();
        playerHealth = player.GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (enemyHealth.IsDead)
        {
            agent.isStopped = true;
            return;
        }
        if (isStaggered) return;

        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

        if (!playerInAttackRange) ChasePlayer();
        if (playerInAttackRange) AttackPlayer();
    }

    private void ChasePlayer()
    {
        agent.SetDestination(player.position);
    }

    private void AttackPlayer()
    {
        agent.SetDestination(transform.position);
        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            alreadyAttacked = true;
            attackRoutine = StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        anim.Play("Windup");
        FindAnyObjectByType<AudioManager>().PlaySfx("Enemy Windup");
        yield return new WaitForSeconds(attackWindup);
        if (enemyHealth.IsDead) yield break;

        if (playerInAttackRange && !playerHealth.IsDead)
        {
            if (playerParry.TryParry(transform))
            {
                Stagger();
                yield break;
            }
            playerHealth.TakeDamage(attackDamage);
        }

        anim.Play("Attack");
        FindAnyObjectByType<AudioManager>().PlaySfx("Enemy Attack");
        yield return new WaitForSeconds(timeBetweenAttacks);
        alreadyAttacked = false;
    }

    public void Stagger()
    {
        if (isStaggered) return;
        if (attackRoutine != null) StopCoroutine(attackRoutine);
        StartCoroutine(StaggerRoutine());
    }

    private IEnumerator StaggerRoutine()
    {
        isStaggered = true;
        agent.isStopped = true;
        
        anim.Play("Stagger");
        FindAnyObjectByType<AudioManager>().PlaySfx("Enemy Stagger");

        yield return new WaitForSeconds(staggerDuration);

        anim.CrossFadeInFixedTime("Idle", 0.1f);
        agent.isStopped = false;
        isStaggered = false;
        alreadyAttacked = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}