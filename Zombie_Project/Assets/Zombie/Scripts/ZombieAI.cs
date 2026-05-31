using UnityEngine;
using UnityEngine.AI;

public class ZombieAI : MonoBehaviour
{
    [Header("설정")]
    public float attackRange = 1.5f;
    public float attackDamage = 10f;
    public float attackDelay = 1.0f;

    private NavMeshAgent agent;
    private Transform playerTarget;
    private Animator anim;
    private PlayerHealth playerHealth;

    private bool isPlayerFound = false;
    private float lastAttackTime = 0f;

    public bool isDead = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerTarget = player.transform;
            playerHealth = player.GetComponent<PlayerHealth>();
            isPlayerFound = true;
        }

        // [핵심 추가 1] 태어나자마자 가까운 땅으로 강제 이동(Warp) 시킴!
        // 이걸 하면 "땅에 안 붙어있다"는 에러가 99% 사라집니다.
        if (agent != null && agent.enabled)
        {
            NavMeshHit hit;
            // 내 위치 근처 5m 안에서 가장 가까운 땅을 찾음
            if (NavMesh.SamplePosition(transform.position, out hit, 5.0f, NavMesh.AllAreas))
            {
                agent.Warp(hit.position); // 그 땅으로 순간이동!
            }
        }
    }

    void Update()
    {
        if (isDead || !isPlayerFound || playerTarget == null) return;

        // [핵심 추가 2] 에이전트가 꺼져있거나 땅에 없으면 절대 건드리지 않음
        if (!agent.enabled || !agent.isOnNavMesh) return;

        float distance = Vector3.Distance(transform.position, playerTarget.position);

        if (distance <= attackRange)
        {
            // [안전장치] 땅에 있을 때만 멈춤 명령
            if (agent.isOnNavMesh) agent.isStopped = true;

            transform.LookAt(playerTarget);

            if (Time.time >= lastAttackTime + attackDelay)
            {
                Attack();
                lastAttackTime = Time.time;
            }
        }
        else
        {
            // [안전장치] 땅에 있을 때만 이동 명령
            if (agent.isOnNavMesh)
            {
                agent.isStopped = false;
                agent.SetDestination(playerTarget.position);
            }

            if (anim != null) anim.SetBool("Attack", false);
        }

        if (anim != null)
        {
            anim.SetFloat("Speed", agent.velocity.magnitude);
        }
    }

    void Attack()
    {
        if (anim != null) anim.SetTrigger("Attack");

        if (playerHealth != null)
        {
            playerHealth.OnDamage(attackDamage, transform.position, Vector3.zero);
        }
    }
}