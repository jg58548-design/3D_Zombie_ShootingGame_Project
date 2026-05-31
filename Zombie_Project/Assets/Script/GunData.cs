using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable/GunData", fileName = "Gun Data")]
public class GunData : ScriptableObject
{
    public AudioClip shotClip;
    public AudioClip reloadClip;

    public float damage = 20;

    public int startAmmoRemain = 180;
    public int magCapacity = 30;

    public float timeBetFire = 0.2f;
    public float reloadTime = 1.8f;

    public bool isAutomatic = false;
    public bool isSpecialWeapon = false;
}