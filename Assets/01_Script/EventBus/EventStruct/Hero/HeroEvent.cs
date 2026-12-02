// ── 영웅 소환/합성: UI가 발행하는 "요청" ──────────────────────
public readonly struct SummonHeroRequestedEvent { }

public readonly struct MergeHeroRequestedEvent
{
    public readonly WeaponDataSO Data;   // 이 무기를 든 영웅끼리 합성
    public MergeHeroRequestedEvent(WeaponDataSO data) => Data = data;
}

// 필드 영웅 구성이 바뀌었을 때 (UI는 HeroRoster에서 개수/비용을 읽음)
public readonly struct HeroRosterChangedEvent { }