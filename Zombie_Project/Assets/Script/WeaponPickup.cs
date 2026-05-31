using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [Header("무기 데이터 설정")]
    public GunData weaponData; 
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

        if (gun != null && weaponData != null)
        {
            gun.EquipNewGun(weaponData);

            Debug.Log($"[WeaponItem] 무기 교체! -> {weaponData.name}");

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
}
