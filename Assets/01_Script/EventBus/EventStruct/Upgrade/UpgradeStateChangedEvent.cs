// 업그레이드: UpgradeSystem이 발행하는 현재 상태 (UI 갱신용)
public readonly struct UpgradeStateChangedEvent
{
    public readonly int AttackLevel;
    public readonly int SpeedLevel;
    public readonly int AttackCost;   // 다음 레벨업 비용
    public readonly int SpeedCost;
    public readonly bool AttackMaxed; // 맥스레벨
    public readonly bool SpeedMaxed;

    public UpgradeStateChangedEvent(int attackLevel, int speedLevel,
        int attackCost, int speedCost, bool attackMaxed, bool speedMaxed)
    {
        AttackLevel = attackLevel;
        SpeedLevel = speedLevel;
        AttackCost = attackCost;
        SpeedCost = speedCost;
        AttackMaxed = attackMaxed;
        SpeedMaxed = speedMaxed;
    }
}