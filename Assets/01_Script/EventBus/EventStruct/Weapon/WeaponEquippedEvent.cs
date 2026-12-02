public readonly struct WeaponEquippedEvent         // 장착 무기 변경
{
    public readonly WeaponDataSO Data;
    public WeaponEquippedEvent(WeaponDataSO data) => Data = data;
}