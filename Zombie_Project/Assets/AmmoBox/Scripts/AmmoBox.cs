using UnityEngine;

public class AmmoBoxPickup : MonoBehaviour
{
    public int ammoAmount = 20;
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

        Gun gun = other.GetComponentInChildren<Gun>();
        if (gun != null)
        {
            gun.ammoRemain += ammoAmount; 
            Debug.Log($"[AmmoBox] +{ammoAmount} Ammo Added!");
        }
        AudioSource playerAudio = other.GetComponent<AudioSource>();

        if (playerAudio != null && pickupClip != null)
        {
            playerAudio.PlayOneShot(pickupClip);
        }
        else if (pickupClip != null)
        {
            AudioSource.PlayClipAtPoint(pickupClip, transform.position);
        }

        Destroy(gameObject);
    }
}