public readonly struct PermanentAttackUpgradeRequestedEvent { }   // UI → RebirthUpgradeSystem (요청)

public readonly struct PermanentUpgradeStateChangedEvent          // 현재 상태 (UI 갱신용)
{
    public readonly int Level;
    public readonly int Cost;          // 다음 레벨업 비용 (환생 재화)
    public readonly bool Maxed;
    public readonly float Multiplier;  // 현재 영구 공격력 배율

    public PermanentUpgradeStateChangedEvent(int level, int cost, bool maxed, float multiplier)
    {
        Level = level;
        Cost = cost;
        Maxed = maxed;
        Multiplier = multiplier;
    }
}