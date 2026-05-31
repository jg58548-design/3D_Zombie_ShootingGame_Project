using UnityEngine;
using UnityEngine.AI;

public class ZombieHealth : MonoBehaviour, IDamageable
{
    [Header("체력 랜덤값")]
    public float minHp = 30f;
    public float maxHp = 100f;
    public float hp;

    [Header("피 이펙트")]
    public GameObject bloodEffectPrefab;

    [Header("아이템 드랍 - 총알박스")]
    public GameObject ammoBoxPrefab;
    [Range(0f, 1f)]
    public float ammoDropChance = 0.3f;

    [Header("아이템 드랍 - 회복아이템")]
    public GameObject healItemPrefab;
    [Range(0f, 1f)]
    public float healDropChance = 0.2f;

    public bool isDead = false;

    private Animator anim;
    private NavMeshAgent agent;
    private Collider col;

    void Awake()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        col = GetComponent<Collider>();

        hp = Random.Range(minHp, maxHp);
    }

    void Start()
    {
        GameOverManager manager = FindObjectOfType<GameOverManager>();
        if (manager != null)
        {
            manager.RegisterZombie();
        }
    }

    // [추가된 부분 1] 좀비가 땅 밑으로 떨어지면 삭제하는 기능
    void Update()
    {
        // 좀비가 맵 아래(Y축 -10)로 떨어졌다면?
        if (transform.position.y < -10f)
        {
            // 즉시 삭제 (이렇게 해야 스포너가 적이 사라진 걸로 인식함)
            Destroy(gameObject);
        }
    }

    public void OnDamage(float damage, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (isDead) return;

        hp -= damage;

        if (bloodEffectPrefab != null)
        {
            GameObject effect = Instantiate(bloodEffectPrefab, hitPoint, Quaternion.LookRotation(hitNormal));
            Destroy(effect, 1.5f);
        }

        if (hp <= 0)
            Die();
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // [추가된 부분 2] 죽는 순간 'Enemy' 태그를 떼버림!
        // 그래야 시체가 바닥에 누워있어도 스포너가 "아, 적 죽었네" 하고 카운트를 줄임.
        gameObject.tag = "Untagged";

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        if (col != null)
            col.enabled = false;

        if (anim != null)
            anim.SetTrigger("Die");

        ZombieAI ai = GetComponent<ZombieAI>();
        if (ai != null)
            ai.enabled = false;

        GameOverManager manager = FindObjectOfType<GameOverManager>();
        if (manager != null)
        {
            manager.OnZombieDead();
        }

        TryDropItem();

        // 시체는 5초 뒤에 사라짐
        Destroy(gameObject, 5f);
    }

    void TryDropItem()
    {
        Vector3 dropPos = transform.position + Vector3.up * 0.5f;

        if (ammoBoxPrefab != null && Random.value <= ammoDropChance)
        {
            GameObject box = Instantiate(ammoBoxPrefab, dropPos, Quaternion.identity);
            Destroy(box, 30f);
            Debug.Log("🎁 AmmoBox 드랍!");
        }

        if (healItemPrefab != null && Random.value <= healDropChance)
        {
            GameObject heal = Instantiate(healItemPrefab, dropPos, Quaternion.identity);
            Destroy(heal, 30f);
            Debug.Log("💚 Healing Item 드랍!");
        }
    }
}