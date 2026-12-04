using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    [SerializeField] private int startGold = 0;
    [SerializeField] private int startExp = 0;

    public int Gold { get; private set; }
    public int Exp { get; private set; }
    public int RebirthPoints { get; private set; }   // 환생 재화 (환생해도 유지)

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Gold = startGold;
        Exp = startExp;
    }

    private void OnEnable()
    {
        EventBus.Subscribe<EnemyDiedEvent>(OnEnemyDied);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<EnemyDiedEvent>(OnEnemyDied);
    }

    private void Start()
    {
        PublishGold();          // UI가 구독을 마친 뒤 초기 값 표시
        PublishExp();
        PublishRebirthPoints();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // 적 처치 보상
    private void OnEnemyDied(EnemyDiedEvent e)
    {
        if (e.Enemy == null || e.Enemy.Data == null) return;
        AddGold(e.Enemy.Data.RewardGold);
        AddExp(e.Enemy.Data.RewardExp);
    }

    public void AddGold(int amount)
    {
        if (amount <= 0) return;
        Gold += amount;
        PublishGold();
    }

    public void AddExp(int amount)
    {
        if (amount <= 0) return;
        Exp += amount;
        PublishExp();
    }

    public void AddRebirthPoints(int amount)
    {
        if (amount <= 0) return;
        RebirthPoints += amount;
        PublishRebirthPoints();
    }

    // 환생 시 이번 회차의 골드/경험치만 초기화 (환생 재화는 유지)
    public void ResetRunCurrencies()
    {
        Gold = startGold;
        Exp = startExp;
        PublishGold();
        PublishExp();
    }

    public bool CanAfford(int cost) => Gold >= cost;

    // 충분하면 차감하고 true, 부족하면 아무 일 없이 false
    public bool TrySpend(int cost)
    {
        if (cost < 0 || Gold < cost) return false;
        Gold -= cost;
        PublishGold();
        return true;
    }

    public bool TrySpendRebirthPoints(int cost)
    {
        if (cost < 0 || RebirthPoints < cost) return false;
        RebirthPoints -= cost;
        PublishRebirthPoints();
        return true;
    }

    private void PublishGold() => EventBus.Publish(new GoldChangedEvent(Gold));
    private void PublishExp() => EventBus.Publish(new ExpChangedEvent(Exp));
    private void PublishRebirthPoints() => EventBus.Publish(new RebirthPointsChangedEvent(RebirthPoints));
}