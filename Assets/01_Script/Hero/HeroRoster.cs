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
    [SerializeField] private Transform spawnCenter;    // 카메라가 없을 때만 쓰는 대체 기준점
    [SerializeField] private float spawnRadius = 2f;   // 카메라 중심에서 이 반경 안에 소환
    [SerializeField] private float minSpawnGap = 0.8f; // 기존 영웅과 최소 간격 (겹침 방지)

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
        EventBus.Subscribe<RebirthPerformedEvent>(OnRebirth);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<SummonHeroRequestedEvent>(OnSummonRequested);
        EventBus.Unsubscribe<MergeHeroRequestedEvent>(OnMergeRequested);
        EventBus.Unsubscribe<RebirthPerformedEvent>(OnRebirth);
    }

    private void Start()
    {
        // 기본으로 주어지는 영웅 1명
        Spawn(startingWeapon, FindSpawnPos());
        Publish();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ── 조회 (UI/카메라용) ──────────────────────────────────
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

    // 합성 가능한 무기 중 가장 낮은 등급을 반환 (없으면 null)
    public WeaponDataSO FindMergeable()
    {
        WeaponDataSO best = null;
        for (int i = 0; i < _heroes.Count; i++)
        {
            var h = _heroes[i];
            if (h == null || h.Weapon == null) continue;

            var data = h.Weapon.Data;
            if (!CanMerge(data)) continue;
            if (best == null || data.Grade < best.Grade) best = data;
        }
        return best;
    }

    // 모든 영웅의 평균 위치 (영웅이 없으면 false). 특정 영웅을 저장하지 않으므로 합성으로 사라져도 안전
    public bool TryGetCentroid(out Vector2 center)
    {
        Vector2 sum = Vector2.zero;
        int count = 0;

        for (int i = 0; i < _heroes.Count; i++)
        {
            var h = _heroes[i];
            if (h == null) continue;
            sum += (Vector2)h.transform.position;
            count++;
        }

        center = count > 0 ? sum / count : Vector2.zero;
        return count > 0;
    }

    // ── 소환 ────────────────────────────────────────────────
    private void OnSummonRequested(SummonHeroRequestedEvent e)
    {
        if (maxHeroes > 0 && _heroes.Count >= maxHeroes) return;
        if (CurrencyManager.Instance == null) return;
        if (!CurrencyManager.Instance.TrySpend(SummonCost)) return;   // 골드 부족

        _summonCount++;
        Spawn(startingWeapon, FindSpawnPos());
        Publish();
    }

    // ── 합성: 같은 무기 영웅 N명 제거 → 다음 단계 영웅 1명 생성 ──
    // 제거와 생성이 한 메서드 안에서 끝나므로 목록이 비어 보이는 순간이 없음
    private void OnMergeRequested(MergeHeroRequestedEvent e)
    {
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

    // 카메라 중심 주변에서 기존 영웅과 겹치지 않는 위치를 찾음 (최대 10회 시도)
    private Vector2 FindSpawnPos()
    {
        Vector2 center = GetBasePos();

        for (int attempt = 0; attempt < 10; attempt++)
        {
            Vector2 candidate = center + Random.insideUnitCircle * spawnRadius;
            if (IsFarFromHeroes(candidate)) return candidate;
        }
        return center + Random.insideUnitCircle * spawnRadius;
    }

    private Vector2 GetBasePos()
    {
        Camera cam = Camera.main;
        if (cam != null) return cam.transform.position;   // 2D 직교 카메라는 xy가 화면 중심
        return spawnCenter != null ? (Vector2)spawnCenter.position : (Vector2)transform.position;
    }

    private bool IsFarFromHeroes(Vector2 pos)
    {
        float sqrGap = minSpawnGap * minSpawnGap;
        for (int i = 0; i < _heroes.Count; i++)
        {
            var h = _heroes[i];
            if (h == null) continue;
            if (((Vector2)h.transform.position - pos).sqrMagnitude < sqrGap) return false;
        }
        return true;
    }

    private void Publish() => EventBus.Publish(new HeroRosterChangedEvent());

    private void OnRebirth(RebirthPerformedEvent e)
    {
        for (int i = 0; i < _heroes.Count; i++)
            if (_heroes[i] != null) Destroy(_heroes[i].gameObject);
        _heroes.Clear();
        _summonCount = 0;   // 소환 비용도 초기화

        Spawn(startingWeapon, FindSpawnPos());
        Publish();
    }
}