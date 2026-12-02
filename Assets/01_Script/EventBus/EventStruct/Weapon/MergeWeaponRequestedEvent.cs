public readonly struct MergeWeaponRequestedEvent
{
    public readonly WeaponDataSO Data;
    public MergeWeaponRequestedEvent(WeaponDataSO data) => Data = data;
}