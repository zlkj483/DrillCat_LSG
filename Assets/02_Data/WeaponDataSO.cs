using UnityEngine;

[CreateAssetMenu(fileName = "WeaponDataSO", menuName = "Data/Weapon")]
public class WeaponDataSO : ScriptableObject
{
    [Header("기본 정보")]
    [SerializeField] private int id;
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;

    [Header("전투 수치")]
    [SerializeField] private float baseAttack = 10f;
    [SerializeField] private float attackSpeed = 1f;    // 공속
    [SerializeField] private float attackRange = 3f;    // 사거리
    [SerializeField] private int projectileCount = 1;   // 발사 수
    [SerializeField] private int grade;
    [SerializeField] private WeaponDataSO nextWeapon;

    [Header("연출")]
    [SerializeField] private float spreadAngle = 10f;   // 다발일 때 탄 사이 각도
    [SerializeField] private Projectile projectilePrefab;

    public int Id => id;
    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public float BaseAttack => baseAttack; // 공격력
    public float AttackSpeed => attackSpeed; // 공속(연사속도)
    public float AttackRange => attackRange; // 사거리
    public int ProjectileCount => projectileCount; // 다발 수
    public float SpreadAngle => spreadAngle; // 각도(다발일 때)
    public Projectile ProjectilePrefab => projectilePrefab;
    public int Grade => grade;
    public WeaponDataSO NextWeapon => nextWeapon;

    private void OnValidate()
    {
        attackSpeed = Mathf.Max(0.01f, attackSpeed);
        projectileCount = Mathf.Max(1, projectileCount);
    }
}