using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RebirthUI : MonoBehaviour
{
    [Header("환생 버튼")]
    [SerializeField] private Button rebirthButton;
    [SerializeField] private TMP_Text rewardPreviewText;    // 예: "+120"

    [Header("보유 환생 재화 (선택)")]
    [SerializeField] private TMP_Text rebirthPointsText;

    [Header("확인 팝업 (선택, 비우면 바로 환생)")]
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    private void OnEnable()
    {
        if (rebirthButton != null) rebirthButton.onClick.AddListener(OnRebirthClicked);
        if (confirmButton != null) confirmButton.onClick.AddListener(OnConfirmClicked);
        if (cancelButton != null) cancelButton.onClick.AddListener(OnCancelClicked);

        EventBus.Subscribe<ExpChangedEvent>(OnExpChanged);
        EventBus.Subscribe<RebirthPointsChangedEvent>(OnRebirthPointsChanged);

        if (confirmPanel != null) confirmPanel.SetActive(false);
        if (CurrencyManager.Instance != null)
            SetPoints(CurrencyManager.Instance.RebirthPoints);
        Refresh();
    }

    private void OnDisable()
    {
        if (rebirthButton != null) rebirthButton.onClick.RemoveListener(OnRebirthClicked);
        if (confirmButton != null) confirmButton.onClick.RemoveListener(OnConfirmClicked);
        if (cancelButton != null) cancelButton.onClick.RemoveListener(OnCancelClicked);

        EventBus.Unsubscribe<ExpChangedEvent>(OnExpChanged);
        EventBus.Unsubscribe<RebirthPointsChangedEvent>(OnRebirthPointsChanged);
    }

    private void OnRebirthClicked()
    {
        // 되돌릴 수 없는 동작이라 확인 팝업이 있으면 먼저 띄움
        if (confirmPanel != null) confirmPanel.SetActive(true);
        else RequestRebirth();
    }

    private void OnConfirmClicked()
    {
        if (confirmPanel != null) confirmPanel.SetActive(false);
        RequestRebirth();
    }

    private void OnCancelClicked()
    {
        if (confirmPanel != null) confirmPanel.SetActive(false);
    }

    private void RequestRebirth() => EventBus.Publish(new RebirthRequestedEvent());

    private void OnExpChanged(ExpChangedEvent e) => Refresh();
    private void OnRebirthPointsChanged(RebirthPointsChangedEvent e) => SetPoints(e.Points);

    private void Refresh()
    {
        int reward = RebirthSystem.Instance != null ? RebirthSystem.Instance.PreviewReward : 0;

        if (rewardPreviewText != null) rewardPreviewText.text = $"+{reward:N0}";
        if (rebirthButton != null) rebirthButton.interactable = reward > 0;
    }

    private void SetPoints(int points)
    {
        if (rebirthPointsText != null) rebirthPointsText.text = points.ToString("N0");
    }
}