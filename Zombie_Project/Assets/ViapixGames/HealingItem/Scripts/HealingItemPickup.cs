using UnityEngine;

public class HealingItemPickup : MonoBehaviour
{
    [Header("아이템 설정")]
    public float healAmount = 20f;
    public float lifeTime = 20f;

    [Header("사운드 설정")]
    public AudioClip pickupClip; 

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerHealth player = other.GetComponent<PlayerHealth>();

        if (player != null)
        {
            player.RestoreHealth(healAmount);
            Debug.Log($"[HealItem] +{healAmount} HP 회복!");

            AudioSource playerAudio = other.GetComponent<AudioSource>();
            if (playerAudio != null && pickupClip != null)
            {
                playerAudio.PlayOneShot(pickupClip);
            }
            else if (pickupClip != null)
            {
                AudioSource.PlayClipAtPoint(pickupClip, transform.position);
            }
        }

        Destroy(gameObject);
    }
}