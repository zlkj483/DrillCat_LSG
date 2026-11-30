using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ProjectilePool : MonoBehaviour
{
    private static ProjectilePool _instance;
    private static bool _isQuitting;

    public static ProjectilePool Instance
    {
        get
        {
            if (_isQuitting) return null; // 종료 중에는 새로 만들지 않음

            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ProjectilePool>();
                if (_instance == null)
                    _instance = new GameObject("ProjectilePool").AddComponent<ProjectilePool>();
            }
            return _instance;
        }
    }

    // Enter Play Mode 옵션(도메인 리로드 끔) 대비: static 값 초기화
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _instance = null;
        _isQuitting = false;
    }

    // 풀 관리
    private const int DefaultCapacity = 20;
    private const int MaxSize = 200;

    private readonly Dictionary<Projectile, IObjectPool<Projectile>> _pools = new();

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    private void OnApplicationQuit() => _isQuitting = true;

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }

    /// 풀에서 투사체를 꺼내 위치를 지정해 반환 (활성화된 상태)
    public Projectile Get(Projectile prefab, Vector3 position)
    {
        Projectile p = GetOrCreatePool(prefab).Get();
        p.transform.position = position;
        return p;
    }

    /// 씬 시작 시 미리 N개 만들어 두기 (첫 교전 렉 방지)
    public void Prewarm(Projectile prefab, int count)
    {
        var pool = GetOrCreatePool(prefab);
        var temp = new List<Projectile>(count);

        for (int i = 0; i < count; i++) temp.Add(pool.Get());
        for (int i = 0; i < temp.Count; i++) pool.Release(temp[i]);
    }

    /// 모든 풀 비우기 (스테이지 전환/재시작용)
    public void Clear()
    {
        foreach (var pool in _pools.Values) pool.Clear();
        _pools.Clear();
    }

    private IObjectPool<Projectile> GetOrCreatePool(Projectile prefab)
    {
        if (!_pools.TryGetValue(prefab, out var pool))
        {
            pool = CreatePool(prefab);
            _pools[prefab] = pool;
        }
        return pool;
    }

    private IObjectPool<Projectile> CreatePool(Projectile prefab)
    {
        IObjectPool<Projectile> pool = null;
        pool = new ObjectPool<Projectile>(
            createFunc: () =>
            {
                Projectile p = Instantiate(prefab, transform);
                p.SetPool(pool);
                return p;
            },
            actionOnGet: p => p.gameObject.SetActive(true),
            actionOnRelease: p => p.gameObject.SetActive(false),
            actionOnDestroy: p => { if (p != null) Destroy(p.gameObject); },
            collectionCheck: false,
            defaultCapacity: DefaultCapacity,
            maxSize: MaxSize
        );
        return pool;
    }
}