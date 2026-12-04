using System;
using UnityEngine;

// 업그레이드 전담. 레벨은 여기서 보관하고 Weapon은 읽기만 함
//  - 골드 강화(공격/공속): 환생하면 초기화
//  - 영구 강화(환생 재화): 환생해도 유지
public class UpgradeSystem : MonoBehaviour
{
    public static UpgradeSystem Instance { get; private set; }

    [Header("공격 업그레이드 (비용 = 기본값 × 증가율^레벨, 단위: 골드)")]
    [SerializeField] private int attackBaseCost = 10;
    [SerializeField] private float attackCostGrowth = 1.15f;
    [SerializeField] private int attackMaxLevel = 10;   // 0 = 무제한

    [Header("공속 업그레이드 (골드)")]
    [SerializeField] private int speedBaseCost = 15;
    [SerializeField] private float speedCostGrowth = 1.15f;
    [SerializeField] private int speedMaxLevel = 10;

    [Header("영구 공격력 (단위: 환생 재화, 환생해도 유지)")]
    [SerializeField] private int permBaseCost = 10;
    [SerializeField] private float permCostGrowth = 1.2f;
    [SerializeField] private float permBonusPerLevel = 0.1f;   // 레벨당 공격력 +10%
    [SerializeField] private int permMaxLevel = 0;             // 0 = 무제한

    private int _attackLevel;
    private int _speedLevel;
    private int _permLevel;

    public int AttackLevel => _attackLevel;
    public int SpeedLevel => _speedLevel;
    public int PermanentLevel => _permLevel;
    public float PermanentAttackMultiplier => 1f + _permLevel * permBonusPerLevel;   // Weapon이 읽는 값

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
        EventBus.Subscribe<AttackUpgradeRequestedEvent>(OnAttackRequested);
        EventBus.Subscribe<SpeedUpgradeRequestedEvent>(OnSpeedRequested);
        EventBus.Subscribe<PermanentAttackUpgradeRequestedEvent>(OnPermanentRequested);
        EventBus.Subscribe<RebirthPerformedEvent>(OnRebirth);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<AttackUpgradeRequestedEvent>(OnAttackRequested);
        EventBus.Unsubscribe<SpeedUpgradeRequestedEvent>(OnSpeedRequested);
        EventBus.Unsubscribe<PermanentAttackUpgradeRequestedEvent>(OnPermanentRequested);
        EventBus.Unsubscribe<RebirthPerformedEvent>(OnRebirth);
    }

    private void Start()
    {
        PublishState();
        PublishPermanentState();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public int GetAttackCost() => CalcCost(attackBaseCost, attackCostGrowth, _attackLevel);
    public int GetSpeedCost() => CalcCost(speedBaseCost, speedCostGrowth, _speedLevel);
    public int GetPermanentCost() => CalcCost(permBaseCost, permCostGrowth, _permLevel);

    private static int CalcCost(int baseCost, float growth, int level)
    {
        double cost = baseCost * Math.Pow(growth, level);
        return (int)Math.Min(Math.Ceiling(cost), int.MaxValue);
    }

    private static bool IsMaxed(int level, int maxLevel) => maxLevel > 0 && level >= maxLevel;

    // ── 골드 강화 ───────────────────────────────────────────
    private void OnAttackRequested(AttackUpgradeRequestedEvent e)
    {
        if (CurrencyManager.Instance == null) return;
        if (IsMaxed(_attackLevel, attackMaxLevel)) return;
        if (!CurrencyManager.Instance.TrySpend(GetAttackCost())) return;

        _attackLevel++;
        PublishState();
    }

    private void OnSpeedRequested(SpeedUpgradeRequestedEvent e)
    {
        if (CurrencyManager.Instance == null) return;
        if (IsMaxed(_speedLevel, speedMaxLevel)) return;
        if (!CurrencyManager.Instance.TrySpend(GetSpeedCost())) return;

        _speedLevel++;
        PublishState();
    }

    // ── 영구 강화 (환생 재화) ────────────────────────────────
    private void OnPermanentRequested(PermanentAttackUpgradeRequestedEvent e)
    {
        if (CurrencyManager.Instance == null) return;
        if (IsMaxed(_permLevel, permMaxLevel)) return;
        if (!CurrencyManager.Instance.TrySpendRebirthPoints(GetPermanentCost())) return;

        _permLevel++;
        PublishPermanentState();
    }

    // ── 환생: 골드 강화만 초기화, 영구 강화는 유지 ────────────
    private void OnRebirth(RebirthPerformedEvent e)
    {
        _attackLevel = 0;
        _speedLevel = 0;
        PublishState();
    }

    private void PublishState()
    {
        EventBus.Publish(new UpgradeStateChangedEvent(
            _attackLevel, _speedLevel,
            GetAttackCost(), GetSpeedCost(),
            IsMaxed(_attackLevel, attackMaxLevel),
            IsMaxed(_speedLevel, speedMaxLevel)));
    }

    private void PublishPermanentState()
    {
        EventBus.Publish(new PermanentUpgradeStateChangedEvent(
            _permLevel, GetPermanentCost(),
            IsMaxed(_permLevel, permMaxLevel),
            PermanentAttackMultiplier));
    }
}