using System;
using UnityEngine;

// 전체 영웅 공통 강화. 레벨은 여기서 보관하고 Weapon은 읽기만 함
public class UpgradeSystem : MonoBehaviour
{
    public static UpgradeSystem Instance { get; private set; }

    [Header("공격 업그레이드 (비용 = 기본값 × 증가율^레벨)")]
    [SerializeField] private int attackBaseCost = 10;
    [SerializeField] private float attackCostGrowth = 1.15f;
    [SerializeField] private int attackMaxLevel = 10;   // 0 = 무제한

    [Header("공속 업그레이드")]
    [SerializeField] private int speedBaseCost = 15;
    [SerializeField] private float speedCostGrowth = 1.15f;
    [SerializeField] private int speedMaxLevel = 10;

    private int _attackLevel;
    private int _speedLevel;

    public int AttackLevel => _attackLevel;
    public int SpeedLevel => _speedLevel;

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
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<AttackUpgradeRequestedEvent>(OnAttackRequested);
        EventBus.Unsubscribe<SpeedUpgradeRequestedEvent>(OnSpeedRequested);
    }

    private void Start() => PublishState();

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public int GetAttackCost() => CalcCost(attackBaseCost, attackCostGrowth, _attackLevel);
    public int GetSpeedCost() => CalcCost(speedBaseCost, speedCostGrowth, _speedLevel);

    private static int CalcCost(int baseCost, float growth, int level)
    {
        double cost = baseCost * Math.Pow(growth, level);
        return (int)Math.Min(Math.Ceiling(cost), int.MaxValue);
    }

    private static bool IsMaxed(int level, int maxLevel) => maxLevel > 0 && level >= maxLevel;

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

    private void PublishState()
    {
        EventBus.Publish(new UpgradeStateChangedEvent(
            _attackLevel, _speedLevel,
            GetAttackCost(), GetSpeedCost(),
            IsMaxed(_attackLevel, attackMaxLevel),
            IsMaxed(_speedLevel, speedMaxLevel)));
    }
}