using System.Collections;
using UnityEngine;
using UnityEngine.AI; // NavMesh 사용을 위해 필수
using TMPro;

public class WaveManager : MonoBehaviour
{
    [Header("스폰 범위 설정 (랜덤)")]
    public Vector2 areaSize = new Vector2(40f, 40f); // 가로 세로 40m 구역

    [Header("좀비 설정")]
    public GameObject zombiePrefab;   // 좀비 프리팹

    [Header("웨이브 난이도 설정")]
    public int currentWave = 0;
    public int baseZombieCount = 5;   // 1라운드 좀비 수
    public int addCountPerWave = 3;   // 라운드마다 늘어날 수

    [Header("UI 연결")]
    public GameObject wavePanel;      // 검은 배경 패널
    public TextMeshProUGUI waveText;  // "ROUND 1" 텍스트

    private bool isWaveInProgress = false;

    // 에디터에서 스폰 범위를 눈으로 보여주는 기능 (빨간 박스)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawCube(transform.position, new Vector3(areaSize.x, 1f, areaSize.y));
    }

    void Start()
    {
        StartCoroutine(StartNextWaveRoutine());
    }

    void Update()
    {
        if (!isWaveInProgress) return;

        // Enemy 태그를 가진 좀비가 다 죽었는지 확인
        int zombiesAlive = GameObject.FindGameObjectsWithTag("Enemy").Length;

        if (zombiesAlive == 0)
        {
            isWaveInProgress = false;
            StartCoroutine(StartNextWaveRoutine());
        }
    }

    IEnumerator StartNextWaveRoutine()
    {
        currentWave++;

        // UI 연출
        if (wavePanel != null) wavePanel.SetActive(true);
        if (waveText != null) waveText.text = "ROUND " + currentWave;

        Debug.Log($"=== Round {currentWave} 대기 중... ===");

        // 3초 대기
        yield return new WaitForSeconds(3.0f);

        if (wavePanel != null) wavePanel.SetActive(false);

        // 좀비 소환
        int spawnCount = baseZombieCount + ((currentWave - 1) * addCountPerWave);

        for (int i = 0; i < spawnCount; i++)
        {
            SpawnZombie();
            yield return new WaitForSeconds(1.0f);
        }

        isWaveInProgress = true;
    }

    void SpawnZombie()
    {
        if (zombiePrefab == null) return;

        // [핵심] 일일이 포인트를 지정하는 게 아니라, 계산으로 좌표를 구함
        Vector3 randomPos = GetRandomPointInArea();

        GameObject newZombie = Instantiate(zombiePrefab, randomPos, Quaternion.identity);

        // 라운드가 높을수록 체력 증가
        ZombieHealth zHealth = newZombie.GetComponent<ZombieHealth>();
        if (zHealth != null)
        {
            zHealth.maxHp += (currentWave * 10);
            zHealth.hp = zHealth.maxHp;
        }
    }

    // 님께서 원래 쓰시던 그 랜덤 좌표 로직입니다!
    Vector3 GetRandomPointInArea()
    {
        Vector3 center = transform.position;
        float halfX = areaSize.x / 2f;
        float halfZ = areaSize.y / 2f;

        // 1. 네모 범위 안에서 아무 데나 찍음
        Vector3 randomPos = new Vector3(
            Random.Range(center.x - halfX, center.x + halfX),
            center.y,
            Random.Range(center.z - halfZ, center.z + halfZ)
        );

        // 2. 그 위치 근처에 NavMesh(갈 수 있는 땅)가 있는지 확인
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPos, out hit, 5f, NavMesh.AllAreas))
        {
            return hit.position; // 유효한 땅이면 그 위치 반환
        }

        // 땅을 못 찾으면 그냥 센터 반환
        return center;
    }
}