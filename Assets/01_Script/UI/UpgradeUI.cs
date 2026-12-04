using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeUI : MonoBehaviour
{
    [Header("공격 업그레이드 (골드)")]
    [SerializeField] private Button attackButton;
    [SerializeField] private TMP_Text attackLevelText;
    [SerializeField] private TMP_Text attackCostText;

    [Header("공속 업그레이드 (골드)")]
    [SerializeField] private Button speedButton;
    [SerializeField] private TMP_Text speedLevelText;
    [SerializeField] private TMP_Text speedCostText;

    [Header("영구 공격력 (환생 재화)")]
    [SerializeField] private Button permButton;
    [SerializeField] private TMP_Text permLevelText;
    [SerializeField] private TMP_Text permCostText;
    [SerializeField] private TMP_Text permMultiplierText;   // 선택: 예) "공격력 x1.30"

    private UpgradeStateChangedEvent _state;
    private bool _hasState;
    private int _gold;

    private PermanentUpgradeStateChangedEvent _permState;
    private bool _hasPermState;
    private int _points;

    private void OnEnable()
    {
        if (attackButton != null) attackButton.onClick.AddListener(OnAttackClicked);
        if (speedButton != null) speedButton.onClick.AddListener(OnSpeedClicked);
        if (permButton != null) permButton.onClick.AddListener(OnPermClicked);

        EventBus.Subscribe<UpgradeStateChangedEvent>(OnStateChanged);
        EventBus.Subscribe<GoldChangedEvent>(OnGoldChanged);
        EventBus.Subscribe<PermanentUpgradeStateChangedEvent>(OnPermStateChanged);
        EventBus.Subscribe<RebirthPointsChangedEvent>(OnPointsChanged);

        // 이미 존재하는 값으로 초기화 (이벤트를 놓쳤을 경우 대비)
        if (CurrencyManager.Instance != null)
        {
            _gold = CurrencyManager.Instance.Gold;
            _points = CurrencyManager.Instance.RebirthPoints;
        }
        Refresh();
    }

    private void OnDisable()
    {
        if (attackButton != null) attackButton.onClick.RemoveListener(OnAttackClicked);
        if (speedButton != null) speedButton.onClick.RemoveListener(OnSpeedClicked);
        if (permButton != null) permButton.onClick.RemoveListener(OnPermClicked);

        EventBus.Unsubscribe<UpgradeStateChangedEvent>(OnStateChanged);
        EventBus.Unsubscribe<GoldChangedEvent>(OnGoldChanged);
        EventBus.Unsubscribe<PermanentUpgradeStateChangedEvent>(OnPermStateChanged);
        EventBus.Unsubscribe<RebirthPointsChangedEvent>(OnPointsChanged);
    }

    // 버튼은 "요청"만 발행. 비용 확인/차감/레벨업은 UpgradeSystem이 담당
    private void OnAttackClicked() => EventBus.Publish(new AttackUpgradeRequestedEvent());
    private void OnSpeedClicked() => EventBus.Publish(new SpeedUpgradeRequestedEvent());
    private void OnPermClicked() => EventBus.Publish(new PermanentAttackUpgradeRequestedEvent());

    private void OnStateChanged(UpgradeStateChangedEvent e)
    {
        _state = e;
        _hasState = true;
        Refresh();
    }

    private void OnPermStateChanged(PermanentUpgradeStateChangedEvent e)
    {
        _permState = e;
        _hasPermState = true;
        Refresh();
    }

    private void OnGoldChanged(GoldChangedEvent e)
    {
        _gold = e.Gold;
        Refresh();
    }

    private void OnPointsChanged(RebirthPointsChangedEvent e)
    {
        _points = e.Points;
        Refresh();
    }

    private void Refresh()
    {
        RefreshGoldUpgrades();
        RefreshPermanent();
    }

    private void RefreshGoldUpgrades()
    {
        if (!_hasState) return;

        if (attackLevelText != null) attackLevelText.text = $"Lv.{_state.AttackLevel}";
        if (speedLevelText != null) speedLevelText.text = $"Lv.{_state.SpeedLevel}";

        if (attackCostText != null)
            attackCostText.text = _state.AttackMaxed ? "MAX" : _state.AttackCost.ToString("N0");
        if (speedCostText != null)
            speedCostText.text = _state.SpeedMaxed ? "MAX" : _state.SpeedCost.ToString("N0");

        // 최대 레벨이거나 골드가 부족하면 버튼 비활성화
        if (attackButton != null)
            attackButton.interactable = !_state.AttackMaxed && _gold >= _state.AttackCost;
        if (speedButton != null)
            speedButton.interactable = !_state.SpeedMaxed && _gold >= _state.SpeedCost;
    }

    private void RefreshPermanent()
    {
        if (!_hasPermState) return;

        if (permLevelText != null) permLevelText.text = $"Lv.{_permState.Level}";
        if (permCostText != null)
            permCostText.text = _permState.Maxed ? "MAX" : _permState.Cost.ToString("N0");
        if (permMultiplierText != null)
            permMultiplierText.text = $"공격력 x{_permState.Multiplier:0.00}";

        // 최대 레벨이거나 환생 재화가 부족하면 버튼 비활성화
        if (permButton != null)
            permButton.interactable = !_permState.Maxed && _points >= _permState.Cost;
    }
}