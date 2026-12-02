using UnityEngine;

public class Hero : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float detectRange = 15f;   // 이 범위 안의 적만 추적

    [Header("References")]
    [SerializeField] private Weapon weapon;
    [SerializeField] private SpriteRenderer spriteRenderer; // 좌우 반전용 (선택)

    private Enemy currentTarget;
    private float _nextSearchTime;
    private const float SearchInterval = 0.2f;

    public Weapon Weapon => weapon;

    private void Update()
    {
        if (weapon == null) return;

        // 1. 타겟 확인 (생존 + 탐지 범위 이탈 여부)
        if (!IsValidTarget(currentTarget))
        {
            currentTarget = null;

            if (Time.time >= _nextSearchTime)
            {
                _nextSearchTime = Time.time + SearchInterval;
                FindNearestTarget();
            }
        }

        if (currentTarget == null) return; // Idle

        // 2. 거리 판정: 사거리 밖이면 이동, 안이면 무기에 사격 요청
        Vector2 myPos = transform.position;
        Vector2 targetPos = currentTarget.transform.position;
        float sqrDist = (targetPos - myPos).sqrMagnitude;
        float range = weapon.AttackRange;

        FaceTarget(targetPos.x - myPos.x);

        if (sqrDist > range * range)
            MoveTo(targetPos);
        else
            weapon.TryFire(currentTarget.transform);
    }

    private bool IsValidTarget(Enemy e)
    {
        return e != null && e.gameObject.activeInHierarchy && !e.IsDead;
    }

    private void FindNearestTarget()
    {
        currentTarget = null;
        if (StageEnemyManager.Instance == null) return;

        var enemies = StageEnemyManager.Instance.ActiveEnemies;
        float minSqr = detectRange * detectRange;
        Vector2 myPos = transform.position;

        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy e = enemies[i];
            if (!IsValidTarget(e)) continue;

            float sqr = ((Vector2)e.transform.position - myPos).sqrMagnitude;
            if (sqr <= minSqr)
            {
                minSqr = sqr;
                currentTarget = e;
            }
        }
        //Debug.Log($"[Hero] 탐색: 등록된 적 {StageEnemyManager.Instance.ActiveEnemies.Count}명");
    }

    private void MoveTo(Vector2 targetPos)
    {
        transform.position = Vector2.MoveTowards(
            transform.position, targetPos, moveSpeed * Time.deltaTime);
        //Debug.Log("적 탐지 및 이동");
    }

    private void FaceTarget(float dirX)
    {
        if (spriteRenderer == null || Mathf.Approximately(dirX, 0f)) return;
        spriteRenderer.flipX = dirX < 0f; // 기본 스프라이트가 오른쪽을 보는 경우
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}