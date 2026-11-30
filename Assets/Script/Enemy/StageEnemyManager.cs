using System.Collections.Generic;
using UnityEngine;

public class StageEnemyManager : MonoBehaviour
{
    // 씬 종속 싱글턴 (없으면 자동 생성)
    private static StageEnemyManager _instance;
    private static bool _isQuitting;

    public static StageEnemyManager Instance
    {
        get
        {
            if (_isQuitting) return null;

            if (_instance == null)
            {
                _instance = FindFirstObjectByType<StageEnemyManager>();
                if (_instance == null)
                    _instance = new GameObject("StageEnemyManager").AddComponent<StageEnemyManager>();
            }
            return _instance;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _instance = null;
        _isQuitting = false;
    }

    // ── 적 목록 ─────────────────────────────────────────────
    private readonly List<Enemy> _activeEnemies = new();

    // Hero가 읽기만 하도록 읽기 전용으로 노출
    public IReadOnlyList<Enemy> ActiveEnemies => _activeEnemies;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    private void OnEnable() => EventBus.Subscribe<EnemyDiedEvent>(OnEnemyDied);
    private void OnDisable() => EventBus.Unsubscribe<EnemyDiedEvent>(OnEnemyDied);
    private void OnApplicationQuit() => _isQuitting = true;

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }

    public void Register(Enemy enemy)
    {
        if (enemy != null && !_activeEnemies.Contains(enemy))
            _activeEnemies.Add(enemy);
    }

    // 단순 제거만 함 (비활성화/씬 종료 때도 호출되므로 클리어 판정은 여기서 하지 않음)
    public void Unregister(Enemy enemy)
    {
        _activeEnemies.Remove(enemy);
    }

    // 실제로 "처치"됐을 때만 클리어 여부를 판정
    private void OnEnemyDied(EnemyDiedEvent e)
    {
        _activeEnemies.Remove(e.Enemy);

        if (_activeEnemies.Count == 0)
            EventBus.Publish(new AllEnemiesClearedEvent());
    }
}