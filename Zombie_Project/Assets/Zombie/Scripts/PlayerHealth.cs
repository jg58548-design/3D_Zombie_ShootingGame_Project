using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("HP 설정")]
    public float maxHp = 100f;
    public float hp = 100f;

    [Header("UI 연결")]
    public Image hpFillImage;
    public Image hpFillImage_HUD;
    public GameOverManager gameManager;

    [Header("스크립트 제어")]
    public MonoBehaviour playerController;
    public MonoBehaviour gunScript;

    [Header("사운드 설정")]
    public AudioClip hurtClip;
    public AudioClip deathClip;
    private AudioSource audioSource;

    [Header("피격 효과 (빨간 화면)")]
    public Image damageImage;
    public float flashSpeed = 5f;
    public Color flashColor = new Color(1f, 0f, 0f, 0.4f);

    private bool damaged = false;

    private bool isDead = false;

    void Start()
    {
        hp = maxHp;
        UpdateHPUI();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        if (damageImage != null)
        {
            damageImage.color = Color.clear;
        }
    }

    void Update()
    {
        if (isDead) return;

        if (damaged)
        {
            damageImage.color = flashColor;
        }
        else
        {
            damageImage.color = Color.Lerp(damageImage.color, Color.clear, flashSpeed * Time.deltaTime);
        }

        damaged = false;
    }

    public void OnDamage(float damage, Vector3 hitPoint, Vector3 hitNormal)
    {
        TakeDamage(damage);
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        damaged = true; 

        if (audioSource != null && hurtClip != null)
        {
            audioSource.PlayOneShot(hurtClip);
        }

        hp -= damage;
        if (hp < 0f) hp = 0f;

        UpdateHPUI();

        if (hp <= 0f)
            Die();
    }

    void UpdateHPUI()
    {
        if (hpFillImage != null) hpFillImage.fillAmount = hp / maxHp;
        if (hpFillImage_HUD != null) hpFillImage_HUD.fillAmount = hp / maxHp;
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Player Dead!");

        if (audioSource != null && deathClip != null)
        {
            audioSource.PlayOneShot(deathClip);
        }

        if (damageImage != null)
        {
            damageImage.color = Color.clear;
        }

        if (playerController != null) playerController.enabled = false;
        if (gunScript != null) gunScript.enabled = false;

        if (gameManager != null)
        {
            gameManager.OnPlayerDead();
        }
    }

    public void RestoreHealth(float healAmount)
    {
        if (isDead) return;
        hp += healAmount;
        if (hp > maxHp) hp = maxHp;
        UpdateHPUI();
    }
}