using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Gun : MonoBehaviour
{
    public enum State
    {
        Ready,
        Empty,
        Reloading
    }

    public State state { get; private set; }

    public Transform fireTransform;

    private LineRenderer bulletLineRenderer;
    private AudioSource gunAudioPlayer;

    public GunData gunData;
    private GunData defaultGunData;

    private float fireDistance = 100f;
    private float lastFireTime;

    [Header("타격 판정 설정")]
    public float fireRadius = 0.3f;

    public int ammoRemain = 90;
    public int magAmmo;

    private void Awake()
    {
        gunAudioPlayer = GetComponent<AudioSource>();
        bulletLineRenderer = GetComponent<LineRenderer>();
        bulletLineRenderer.positionCount = 2;
        bulletLineRenderer.enabled = false;

        if (gunData != null)
        {
            defaultGunData = gunData;
        }
    }

    private void OnEnable()
    {
        if (gunData != null)
        {
            ammoRemain = gunData.startAmmoRemain;
            magAmmo = gunData.magCapacity;
        }
        state = State.Ready;
        lastFireTime = 0;
    }

    public void Fire()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (state == State.Ready && Time.time >= lastFireTime + gunData.timeBetFire)
        {
            lastFireTime = Time.time;
            Shot();
        }
    }

    private void Shot()
    {
        RaycastHit hit;
        Vector3 hitPosition = Vector3.zero;

        if (Physics.SphereCast(fireTransform.position, fireRadius, fireTransform.forward, out hit, fireDistance))
        {
            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();

            if (target != null)
            {
                target.OnDamage(gunData.damage, hit.point, hit.normal);
            }
            hitPosition = hit.point;
        }
        else
        {
            hitPosition = fireTransform.position + fireTransform.forward * fireDistance;
        }
        StartCoroutine(ShotEffect(hitPosition));

        magAmmo--;

        if (magAmmo <= 0)
        {
            state = State.Empty;

            if (gunData.isSpecialWeapon && ammoRemain <= 0)
            {
                Debug.Log("특수 무기 탄약 소진! 기본 무기로 복귀합니다.");
                EquipNewGun(defaultGunData);
                return;
            }
        }
    }

    private IEnumerator ShotEffect(Vector3 hitPosition)
    {
        gunAudioPlayer.PlayOneShot(gunData.shotClip);
        bulletLineRenderer.SetPosition(0, fireTransform.position);
        bulletLineRenderer.SetPosition(1, hitPosition);
        bulletLineRenderer.enabled = true;
        yield return new WaitForSeconds(0.02f);
        bulletLineRenderer.enabled = false;
    }

    public bool Reload()
    {
        if (state == State.Reloading || ammoRemain <= 0 || magAmmo >= gunData.magCapacity)
        {
            return false;
        }
        StartCoroutine(ReloadRoutine());
        return true;
    }

    private IEnumerator ReloadRoutine()
    {
        state = State.Reloading;
        gunAudioPlayer.PlayOneShot(gunData.reloadClip);

        yield return new WaitForSeconds(gunData.reloadTime);

        int ammoToFill = gunData.magCapacity - magAmmo;
        if (ammoRemain < ammoToFill)
            ammoToFill = ammoRemain;

        magAmmo += ammoToFill;
        ammoRemain -= ammoToFill;

        state = State.Ready;
    }

    public void AddAmmo(int amount)
    {
        ammoRemain += amount;
        Debug.Log($"[아이템] 탄약 획득! 현재 주머니: {ammoRemain}");
    }

    public void EquipNewGun(GunData newGunData)
    {
        gunData = newGunData;
        ammoRemain = newGunData.startAmmoRemain;
        magAmmo = newGunData.magCapacity;
        state = State.Ready;
        lastFireTime = 0;

        Debug.Log($"무기 교체 완료: {newGunData.name}");
    }
}