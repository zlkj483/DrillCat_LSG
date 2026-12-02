public readonly struct EquipWeaponRequestedEvent
{
    public readonly WeaponDataSO Data;
    public EquipWeaponRequestedEvent(WeaponDataSO data) => Data = data;
}