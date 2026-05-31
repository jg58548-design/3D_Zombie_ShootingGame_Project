using UnityEngine;

public class Item : MonoBehaviour
{
    public enum ItemType
    {
        Ammo,   
        Health  
    }

    [Header("기본 설정")]
    public ItemType itemType; 
    public int value = 30;  
    public float rotateSpeed = 50f; 

    [Header("사운드 설정")]
    public AudioClip pickupClip; 

    void Update()
    {
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bool isUsed = false; 

            if (itemType == ItemType.Ammo)
            {
                Gun gun = other.GetComponentInChildren<Gun>();
                if (gun != null)
                {
                    gun.AddAmmo(value);
                    isUsed = true;
                }
            }

            else if (itemType == ItemType.Health)
            {
                PlayerHealth health = other.GetComponent<PlayerHealth>();
                if (health != null)
                {
                    health.RestoreHealth(value); 
                    isUsed = true;
                }
            }

            if (isUsed)
            {
                if (pickupClip != null)
                {
                    AudioSource.PlayClipAtPoint(pickupClip, transform.position);
                }

                Debug.Log(itemType + " 획득!");
                Destroy(gameObject); 
            }
        }
    }
}
