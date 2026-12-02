using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeUI : MonoBehaviour
{
    [Header("공격 업그레이드")]
    [SerializeField] private Button attackButton;
    [SerializeField] private TMP_Text attackLevelText;
    [SerializeField] private TMP_Text attackCostText;

    [Header("공속 업그레이드")]
    [SerializeField] private Button speedButton;
    [SerializeField] private TMP_Text speedLevelText;
    [SerializeField] private TMP_Text speedCostText;

    private UpgradeStateChangedEvent _state;
    private bool _hasState;
    private int _gold;

    private void OnEnable()
    {
        attackButton.onClick.AddListener(OnAttackClicked);
        speedButton.onClick.AddListener(OnSpeedClicked);

        EventBus.Subscribe<UpgradeStateChangedEvent>(OnStateChanged);
        EventBus.Subscribe<GoldChangedEvent>(OnGoldChanged);

        // 이미 존재하는 골드 값으로 초기화 (이벤트를 놓쳤을 경우 대비)
        if (CurrencyManager.Instance != null) _gold = CurrencyManager.Instance.Gold;
        Refresh();
    }

    private void OnDisable()
    {
        attackButton.onClick.RemoveListener(OnAttackClicked);
        speedButton.onClick.RemoveListener(OnSpeedClicked);

        EventBus.Unsubscribe<UpgradeStateChangedEvent>(OnStateChanged);
        EventBus.Unsubscribe<GoldChangedEvent>(OnGoldChanged);
    }

    // 버튼은 "요청"만 발행. 비용 확인/차감/레벨업은 UpgradeSystem이 담당
    private void OnAttackClicked() => EventBus.Publish(new AttackUpgradeRequestedEvent());
    private void OnSpeedClicked() => EventBus.Publish(new SpeedUpgradeRequestedEvent());

    private void OnStateChanged(UpgradeStateChangedEvent e)
    {
        _state = e;
        _hasState = true;
        Refresh();
    }

    private void OnGoldChanged(GoldChangedEvent e)
    {
        _gold = e.Gold;
        Refresh();
    }

    private void Refresh()
    {
        if (!_hasState) return;

        attackLevelText.text = $"Lv.{_state.AttackLevel}";
        speedLevelText.text = $"Lv.{_state.SpeedLevel}";

        attackCostText.text = _state.AttackMaxed ? "MAX" : _state.AttackCost.ToString("N0");
        speedCostText.text = _state.SpeedMaxed ? "MAX" : _state.SpeedCost.ToString("N0");

        // 최대 레벨이거나 골드가 부족하면 버튼 비활성화
        attackButton.interactable = !_state.AttackMaxed && _gold >= _state.AttackCost;
        speedButton.interactable = !_state.SpeedMaxed && _gold >= _state.SpeedCost;
    }
}