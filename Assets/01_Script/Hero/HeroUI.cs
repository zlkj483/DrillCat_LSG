using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroUI : MonoBehaviour
{
    [Serializable]
    public class MergeEntry
    {
        public WeaponDataSO weapon;     // 재료 무기: 영웅이 지금 들고 있는 무기 (결과는 weapon.NextWeapon)
        public Button button;
        public TMP_Text countText;      // 선택: 예) "1/2"
    }

    [Header("소환")]
    [SerializeField] private Button summonButton;
    [SerializeField] private TMP_Text summonCostText;
    [SerializeField] private TMP_Text heroCountText;    // 선택: 필드 영웅 수

    [Header("합성 (재료 무기 단계별로 하나씩)")]
    [SerializeField] private MergeEntry[] mergeEntries;

    private int _gold;

    private void OnEnable()
    {
        if (summonButton != null) summonButton.onClick.AddListener(OnSummonClicked);

        // 합성 버튼은 이 UI가 소유하므로 비우고 다시 연결
        for (int i = 0; i < mergeEntries.Length; i++)
        {
            var entry = mergeEntries[i];
            if (entry.button == null) continue;

            var weapon = entry.weapon;
            entry.button.onClick.RemoveAllListeners();
            entry.button.onClick.AddListener(() => OnMergeClicked(weapon));
        }

        EventBus.Subscribe<HeroRosterChangedEvent>(OnRosterChanged);
        EventBus.Subscribe<GoldChangedEvent>(OnGoldChanged);

        if (CurrencyManager.Instance != null) _gold = CurrencyManager.Instance.Gold;
        Refresh();
    }

    private void OnDisable()
    {
        if (summonButton != null) summonButton.onClick.RemoveListener(OnSummonClicked);

        for (int i = 0; i < mergeEntries.Length; i++)
        {
            if (mergeEntries[i].button != null)
                mergeEntries[i].button.onClick.RemoveAllListeners();
        }

        EventBus.Unsubscribe<HeroRosterChangedEvent>(OnRosterChanged);
        EventBus.Unsubscribe<GoldChangedEvent>(OnGoldChanged);
    }

    // 버튼은 "요청"만 발행. 비용 확인/차감/생성은 HeroRoster가 담당
    private void OnSummonClicked() => EventBus.Publish(new SummonHeroRequestedEvent());
    private void OnMergeClicked(WeaponDataSO weapon) => EventBus.Publish(new MergeHeroRequestedEvent(weapon));

    private void OnRosterChanged(HeroRosterChangedEvent e) => Refresh();

    private void OnGoldChanged(GoldChangedEvent e)
    {
        _gold = e.Gold;
        Refresh();
    }

    private void Refresh()
    {
        var roster = HeroRoster.Instance;
        if (roster == null) return;

        int cost = roster.SummonCost;
        if (summonCostText != null) summonCostText.text = cost.ToString("N0");
        if (summonButton != null) summonButton.interactable = !roster.IsFull && _gold >= cost;
        if (heroCountText != null) heroCountText.text = roster.HeroCount.ToString();

        for (int i = 0; i < mergeEntries.Length; i++)
        {
            var entry = mergeEntries[i];
            if (entry.weapon == null) continue;

            if (entry.countText != null)
                entry.countText.text = $"{roster.GetCount(entry.weapon)}/{roster.MergeCount}";
            if (entry.button != null)
                entry.button.interactable = roster.CanMerge(entry.weapon);
        }
    }
}