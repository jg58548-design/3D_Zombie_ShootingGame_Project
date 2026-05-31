using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class ZombieSpawner : MonoBehaviour
{
    [Header("스폰 범위 설정")]
    public Vector2 areaSize = new Vector2(40f, 40f);

    [Header("좀비 설정")]
    public GameObject[] zombiePrefabs;

    [Header("웨이브 설정")]
    public int currentWave = 0;
    public int baseZombieCount = 5;
    public int addCountPerWave = 3;

    [Header("UI 연결")]
    public GameObject wavePanel;
    public TextMeshProUGUI waveText;

    private bool isWaveInProgress = false;

    // 범위 그리기
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawCube(transform.position, new Vector3(areaSize.x, 1f, areaSize.y));
    }

    void Start()
    {
        if (zombiePrefabs == null || zombiePrefabs.Length == 0) return;

        // [수정 1] 시작할 때 강제로 0라운드로 초기화 (Inspector 값이 뭐든 상관없음)
        currentWave = 0;

        // [수정 2] 시작할 때 UI를 일단 무조건 끕니다 (화면에 남아있는 거 방지)
        if (wavePanel != null) wavePanel.SetActive(false);

        StartCoroutine(StartNextWaveRoutine());
    }

    void Update()
    {
        // 웨이브 진행 중이 아니면(휴식 시간, 스폰 중) 카운트 체크 안 함
        if (!isWaveInProgress) return;

        // 현재 살아있는 좀비 수 체크
        int zombiesAlive = GameObject.FindGameObjectsWithTag("Enemy").Length;

        if (zombiesAlive == 0)
        {
            // 전투 종료! 다음 라운드 준비
            isWaveInProgress = false;
            StartCoroutine(StartNextWaveRoutine());
        }
    }

    IEnumerator StartNextWaveRoutine()
    {
        // 1. 라운드 숫자 올리기 (0 -> 1)
        currentWave++;

        // 2. UI 켜기
        if (wavePanel != null) wavePanel.SetActive(true);
        if (waveText != null) waveText.text = "ROUND " + currentWave;

        // 3. 3초 대기 (이때 UI가 떠 있음)
        yield return new WaitForSeconds(3.0f);

        // 4. [수정 3] 대기 끝났으니 UI 끄기!
        if (wavePanel != null) wavePanel.SetActive(false);

        // 5. 좀비 소환 시작
        int targetCount = baseZombieCount + ((currentWave - 1) * addCountPerWave);
        int spawnedCount = 0;

        while (spawnedCount < targetCount)
        {
            if (SpawnZombie())
            {
                spawnedCount++;
                yield return new WaitForSeconds(0.5f);
            }
            else
            {
                yield return new WaitForSeconds(0.1f);
            }
        }

        Debug.Log($"Wave {currentWave} 전투 시작!");

        // 6. 소환이 다 끝나야 비로소 "전투 중" 상태로 변경
        // (이게 true가 되어야 Update에서 좀비 수를 세기 시작함)
        isWaveInProgress = true;
    }

    bool SpawnZombie()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 randomPoint = GetRandomPoint();
            NavMeshHit hit;

            if (NavMesh.SamplePosition(randomPoint, out hit, 10.0f, NavMesh.AllAreas))
            {
                int randomIndex = Random.Range(0, zombiePrefabs.Length);
                GameObject selectedZombie = zombiePrefabs[randomIndex];
                GameObject newZombie = Instantiate(selectedZombie, hit.position, Quaternion.identity);

                ZombieHealth zHealth = newZombie.GetComponent<ZombieHealth>();
                if (zHealth != null)
                {
                    zHealth.maxHp += (currentWave * 10);
                    zHealth.hp = zHealth.maxHp;
                }
                return true;
            }
        }
        return false;
    }

    Vector3 GetRandomPoint()
    {
        Vector3 center = transform.position;
        float halfX = areaSize.x / 2f;
        float halfZ = areaSize.y / 2f;

        return new Vector3(
            Random.Range(center.x - halfX, center.x + halfX),
            center.y,
            Random.Range(center.z - halfZ, center.z + halfZ)
        );
    }
}