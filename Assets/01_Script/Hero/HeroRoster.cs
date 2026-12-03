using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

// 필드 위 영웅의 소환/합성을 관리
public class HeroRoster : MonoBehaviour
{
    public static HeroRoster Instance { get; private set; }

    [Header("Spawn")]
    [SerializeField] private Hero heroPrefab;          // Hero + 자식 Weapon이 있는 프리팹 (무기 데이터는 비워둠)
    [SerializeField] private Transform spawnCenter;
    [SerializeField] private float spawnRadius = 2f;

    [Header("Rules")]
    [SerializeField] private WeaponDataSO startingWeapon;   // 1단계 무기
    [SerializeField] private int mergeCount = 2;            // 같은 무기 N명 → 다음 단계 1명
    [SerializeField] private int maxHeroes = 10;            // 0 = 무제한

    [Header("Summon Cost (비용 = 기본값 × 증가율^소환 횟수)")]
    [SerializeField] private int summonBaseCost = 50;
    [SerializeField] private float summonCostGrowth = 1.1f;

    private readonly List<Hero> _heroes = new();
    private int _summonCount;

    public int HeroCount => _heroes.Count;
    public int MergeCount => mergeCount;
    public bool IsFull => maxHeroes > 0 && _heroes.Count >= maxHeroes;
    public int SummonCost
    {
        get
        {
            double cost = summonBaseCost * Math.Pow(summonCostGrowth, _summonCount);
            return (int)Math.Min(Math.Ceiling(cost), int.MaxValue);
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        EventBus.Subscribe<SummonHeroRequestedEvent>(OnSummonRequested);
        EventBus.Subscribe<MergeHeroRequestedEvent>(OnMergeRequested);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<SummonHeroRequestedEvent>(OnSummonRequested);
        EventBus.Unsubscribe<MergeHeroRequestedEvent>(OnMergeRequested);
    }

    private void Start()
    {
        // 기본으로 주어지는 영웅 1명
        Spawn(startingWeapon, RandomSpawnPos());
        Publish();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ── 조회 (UI용) ─────────────────────────────────────────
    public int GetCount(WeaponDataSO data)
    {
        int count = 0;
        for (int i = 0; i < _heroes.Count; i++)
        {
            var h = _heroes[i];
            if (h != null && h.Weapon != null && h.Weapon.Data == data) count++;
        }
        return count;
    }

    public bool CanMerge(WeaponDataSO data) =>
        data != null && data.NextWeapon != null && GetCount(data) >= mergeCount;

    // ── 소환 ────────────────────────────────────────────────
    private void OnSummonRequested(SummonHeroRequestedEvent e)
    {
        if (maxHeroes > 0 && _heroes.Count >= maxHeroes) return;
        if (CurrencyManager.Instance == null) return;
        if (!CurrencyManager.Instance.TrySpend(SummonCost)) return;   // 골드 부족

        _summonCount++;
        Spawn(startingWeapon, RandomSpawnPos());
        Publish();
    }

    // ── 합성: 같은 무기 영웅 N명 제거 → 다음 단계 영웅 1명 생성 ──
    private void OnMergeRequested(MergeHeroRequestedEvent e)
    {
        Debug.Log($"[Merge] data={(e.Data != null ? e.Data.name : "null")}, " +
          $"count={GetCount(e.Data)}, next={(e.Data?.NextWeapon != null ? e.Data.NextWeapon.name : "null")}");
        var data = e.Data;
        if (!CanMerge(data)) return;

        Vector2 spawnPos = Vector2.zero;
        int removed = 0;

        for (int i = _heroes.Count - 1; i >= 0 && removed < mergeCount; i--)
        {
            var h = _heroes[i];
            if (h == null || h.Weapon == null || h.Weapon.Data != data) continue;

            spawnPos = h.transform.position;   // 마지막으로 제거되는 영웅 위치에 생성
            _heroes.RemoveAt(i);
            Destroy(h.gameObject);
            removed++;
        }

        Spawn(data.NextWeapon, spawnPos);
        Publish();
    }

    // ── 생성 ────────────────────────────────────────────────
    private void Spawn(WeaponDataSO data, Vector2 pos)
    {
        if (heroPrefab == null || data == null) return;

        Hero hero = Instantiate(heroPrefab, pos, Quaternion.identity);
        if (hero.Weapon != null) hero.Weapon.Equip(data);
        _heroes.Add(hero);
    }

    private Vector2 RandomSpawnPos()
    {
        Vector2 center = spawnCenter != null ? (Vector2)spawnCenter.position : (Vector2)transform.position;
        return center + Random.insideUnitCircle * spawnRadius;
    }

    private void Publish() => EventBus.Publish(new HeroRosterChangedEvent());
}