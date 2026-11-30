using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private WeaponDataSO data;
    [SerializeField] private Transform firePoint;

    private float _atkMultiplier = 1f;
    private float _lastFireTime;

    public float AttackRange => data != null ? data.AttackRange : 0f;

    // 최종 데미지 계산식: 무기 공격력 × 배율 (계산은 여기 한 곳)
    public float Damage => data != null ? data.BaseAttack * _atkMultiplier : 0f;

    private void Start()
    {
        Equip(data);
    }

    public void Equip(WeaponDataSO newData)
    {
        data = newData;
        _lastFireTime = Time.time;
        if (data.ProjectilePrefab != null)
            ProjectilePool.Instance.Prewarm(data.ProjectilePrefab, 20);
    }

    public void SetAtkMultiplier(float mult) => _atkMultiplier = mult;

    // 발사 성공 시 true
    public bool TryFire(Transform target)
    {
        if (data == null || data.ProjectilePrefab == null || target == null) return false;
        if (ProjectilePool.Instance == null) return false;

        AimAt(target.position);

        float interval = 1f / Mathf.Max(0.001f, data.AttackSpeed);
        if (Time.time < _lastFireTime + interval) return false;

        _lastFireTime = Time.time;
        Fire(target.position);
        Debug.Log("발사완료");
        return true;
    }

    private void Fire(Vector2 targetPos)
    {
        Vector2 origin = firePoint != null ? (Vector2)firePoint.position : (Vector2)transform.position;
        Vector2 toTarget = targetPos - origin;
        float baseAngle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;
        var pool = ProjectilePool.Instance;

        int count = data.ProjectileCount;
        float spread = data.SpreadAngle;
        float damage = Damage; // 발사 시점 값으로 고정

        for (int i = 0; i < count; i++)
        {
            // 중앙 기준 좌우 대칭 (1발이면 offset 0)
            float angleOffset = (i - (count - 1) * 0.5f) * spread;
            float rad = (baseAngle + angleOffset) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            Projectile bullet = pool.Get(data.ProjectilePrefab, origin);
            bullet.Init(dir, damage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }
    private void AimAt(Vector2 targetPos)
    {
        Vector2 dir = targetPos - (Vector2)transform.position;
        if (dir.sqrMagnitude < 0.0001f) return;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}