using TMPro;
using UnityEngine;

public class CurrencyUI : MonoBehaviour
{
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text expText;

    private void OnEnable()
    {
        EventBus.Subscribe<GoldChangedEvent>(OnGoldChanged);
        EventBus.Subscribe<ExpChangedEvent>(OnExpChanged);

        // 이미 존재하는 값으로 초기 표시
        if (CurrencyManager.Instance != null)
        {
            SetGold(CurrencyManager.Instance.Gold);
            SetExp(CurrencyManager.Instance.Exp);
        }
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<GoldChangedEvent>(OnGoldChanged);
        EventBus.Unsubscribe<ExpChangedEvent>(OnExpChanged);
    }

    private void OnGoldChanged(GoldChangedEvent e) => SetGold(e.Gold);
    private void OnExpChanged(ExpChangedEvent e) => SetExp(e.Exp);

    private void SetGold(int gold)
    {
        if (goldText != null) goldText.text = gold.ToString("N0");
    }

    private void SetExp(int exp)
    {
        if (expText != null) expText.text = exp.ToString("N0");
    }
}