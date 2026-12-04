using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private Enemy[] enemyPrefabs;     // 여러 개면 랜덤 선택

    [Header("Area (월드 좌표)")]
    [SerializeField] private Vector2 areaCenter = Vector2.zero;
    [SerializeField] private Vector2 areaSize = new Vector2(40f, 20f);
    [SerializeField] private float minGap = 1.5f;      // 적끼리 최소 간격

    [Header("Rules")]
    [SerializeField] private int targetCount = 30;     // 항상 유지할 활성 적 수
    [SerializeField] private float respawnDelay = 5f;  // 처치 후 재생성까지 대기 시간

    // 프리팹별로 생성된 적 전부 (비활성 = 재사용 가능)
    private readonly Dictionary<Enemy, List<Enemy>> _pools = new();

    private void OnEnable()
    {
        EventBus.Subscribe<EnemyDiedEvent>(OnEnemyDied);
        EventBus.Subscribe<RebirthPerformedEvent>(OnRebirth);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<EnemyDiedEvent>(OnEnemyDied);
        EventBus.Unsubscribe<RebirthPerformedEvent>(OnRebirth);
    }

    private void Start() => Fill();

    // ── 채우기 ──────────────────────────────────────────────
    private void Fill()
    {
        int guard = 0;
        while (CountActive() < targetCount && guard++ < 1000)
            SpawnOne();
    }

    private void SpawnOne()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;

        Enemy prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        if (prefab == null) return;

        if (!_pools.TryGetValue(prefab, out var list))
        {
            list = new List<Enemy>();
            _pools[prefab] = list;
        }

        Vector2 pos = FindSpawnPos();

        // 꺼져 있는 적이 있으면 재사용 (OnEnable에서 HP 초기화 + 매니저 등록)
        for (int i = 0; i < list.Count; i++)
        {
            Enemy e = list[i];
            if (e != null && !e.gameObject.activeSelf)
            {
                e.transform.position = pos;
                e.gameObject.SetActive(true);
                return;
            }
        }

        // 없으면 새로 생성
        Enemy created = Instantiate(prefab, pos, Quaternion.identity, transform);
        list.Add(created);
    }

    // ── 처치 → 일정 시간 뒤 보충 ────────────────────────────
    private void OnEnemyDied(EnemyDiedEvent e) => StartCoroutine(RespawnAfterDelay());

    private IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        if (CountActive() < targetCount) SpawnOne();   // 환생 등으로 이미 채워졌으면 건너뜀
    }

    // ── 환생: 전부 끄고 처음부터 다시 채움 (보상 이벤트 없이 정리) ──
    private void OnRebirth(RebirthPerformedEvent e)
    {
        StopAllCoroutines();

        foreach (var list in _pools.Values)
            for (int i = 0; i < list.Count; i++)
                if (list[i] != null) list[i].gameObject.SetActive(false);

        Fill();
    }

    // ── 위치 / 집계 ─────────────────────────────────────────
    // 기존 적과 minGap 이상 떨어진 위치를 찾음 (최대 10회 시도)
    private Vector2 FindSpawnPos()
    {
        Vector2 half = areaSize * 0.5f;
        Vector2 candidate = areaCenter;

        for (int attempt = 0; attempt < 10; attempt++)
        {
            candidate = areaCenter + new Vector2(
                Random.Range(-half.x, half.x),
                Random.Range(-half.y, half.y));

            if (IsFarFromEnemies(candidate)) return candidate;
        }
        return candidate;
    }

    private bool IsFarFromEnemies(Vector2 pos)
    {
        float sqrGap = minGap * minGap;
        foreach (var list in _pools.Values)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Enemy e = list[i];
                if (e == null || !e.gameObject.activeSelf) continue;
                if (((Vector2)e.transform.position - pos).sqrMagnitude < sqrGap) return false;
            }
        }
        return true;
    }

    private int CountActive()
    {
        int count = 0;
        foreach (var list in _pools.Values)
            for (int i = 0; i < list.Count; i++)
                if (list[i] != null && list[i].gameObject.activeSelf) count++;
        return count;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(areaCenter, areaSize);
    }
}