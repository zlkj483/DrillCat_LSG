using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    [SerializeField] private int startGold = 0;
    [SerializeField] private int startExp = 0;

    public int Gold { get; private set; }
    public int Exp { get; private set; }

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
        PublishGold(); // UI가 구독을 마친 뒤 초기 골드 표시
        PublishExp(); // 경험치도 같이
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

    public void AddExp(int  amount)
    {
        if(amount <= 0) return;
        Exp += amount;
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

    private void PublishGold()
    {
        EventBus.Publish(new GoldChangedEvent(Gold));
    }
    private void PublishExp()
    {
        EventBus.Publish(new ExpChangedEvent(Exp));
    }
}