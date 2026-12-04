using UnityEngine;

// 환생 요청을 검증하고, 보상을 지급한 뒤 "환생 완료"를 알린다.
// 실제 초기화는 각 시스템(업그레이드, 영웅, 적)이 RebirthPerformedEvent를 받아 스스로 수행한다.
public class RebirthSystem : MonoBehaviour
{
    public static RebirthSystem Instance { get; private set; }

    [SerializeField] private float rewardPerExp = 0.1f;   // 경험치 1당 환생 재화 (1 = 얻은 경험치만큼)

    // UI에 보여줄 "지금 환생하면 받는 재화"
    public int PreviewReward
    {
        get
        {
            var currency = CurrencyManager.Instance;
            return currency != null ? CalcReward(currency.Exp) : 0;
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

    private void OnEnable() => EventBus.Subscribe<RebirthRequestedEvent>(OnRebirthRequested);
    private void OnDisable() => EventBus.Unsubscribe<RebirthRequestedEvent>(OnRebirthRequested);

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private int CalcReward(int exp) => Mathf.FloorToInt(exp * rewardPerExp);

    private void OnRebirthRequested(RebirthRequestedEvent e)
    {
        var currency = CurrencyManager.Instance;
        if (currency == null) return;

        Debug.Log("[환생시스템]환생재화 지급");

        int reward = CalcReward(currency.Exp);
        if (reward <= 0) return;   // 받을 게 없으면 환생 불가

        // 순서 중요: 보상을 먼저 계산·지급한 뒤에 경험치를 초기화
        currency.AddRebirthPoints(reward);
        currency.ResetRunCurrencies();

        EventBus.Publish(new RebirthPerformedEvent(reward));
    }
}