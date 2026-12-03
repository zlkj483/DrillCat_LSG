using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroUI : MonoBehaviour
{
    [Header("소환")]
    [SerializeField] private Button summonButton;
    [SerializeField] private TMP_Text summonCostText;
    [SerializeField] private TMP_Text heroCountText;    // 선택: 필드 영웅 수

    [Header("합성 (합성 가능한 영웅이 있으면 활성화)")]
    [SerializeField] private Button mergeButton;

    private int _gold;

    private void OnEnable()
    {
        if (summonButton != null) summonButton.onClick.AddListener(OnSummonClicked);
        if (mergeButton != null) mergeButton.onClick.AddListener(OnMergeClicked);

        EventBus.Subscribe<HeroRosterChangedEvent>(OnRosterChanged);
        EventBus.Subscribe<GoldChangedEvent>(OnGoldChanged);

        if (CurrencyManager.Instance != null) _gold = CurrencyManager.Instance.Gold;
        Refresh();
    }

    private void OnDisable()
    {
        if (summonButton != null) summonButton.onClick.RemoveListener(OnSummonClicked);
        if (mergeButton != null) mergeButton.onClick.RemoveListener(OnMergeClicked);

        EventBus.Unsubscribe<HeroRosterChangedEvent>(OnRosterChanged);
        EventBus.Unsubscribe<GoldChangedEvent>(OnGoldChanged);
    }

    // 버튼은 "요청"만 발행. 비용 확인/차감/생성은 HeroRoster가 담당
    private void OnSummonClicked() => EventBus.Publish(new SummonHeroRequestedEvent());

    private void OnMergeClicked()
    {
        var target = HeroRoster.Instance != null ? HeroRoster.Instance.FindMergeable() : null;
        if (target != null) EventBus.Publish(new MergeHeroRequestedEvent(target));
    }

    private void OnRosterChanged(HeroRosterChangedEvent e) => Refresh();

    private void OnGoldChanged(GoldChangedEvent e)
    {
        _gold = e.Gold;
        Refresh();
    }

    private void Refresh()
    {
        var roster = HeroRoster.Instance;
        if (roster == null) return;   // 반드시 roster를 쓰기 전에 확인

        int cost = roster.SummonCost;
        if (summonCostText != null) summonCostText.text = cost.ToString("N0");
        if (summonButton != null) summonButton.interactable = !roster.IsFull && _gold >= cost;
        if (heroCountText != null) heroCountText.text = roster.HeroCount.ToString();

        if (mergeButton != null) mergeButton.interactable = roster.FindMergeable() != null;
    }
}