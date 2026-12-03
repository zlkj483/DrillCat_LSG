using UnityEngine;

// 모든 영웅의 무게중심을 부드럽게 따라가는 카메라 (메인 카메라에 부착)
public class HeroCameraFollow : MonoBehaviour
{
    [SerializeField] private float smoothTime = 0.3f;

    [Header("이동 범위 제한 (카메라 중심 기준)")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Vector2 minBounds = new Vector2(-10f, -10f);
    [SerializeField] private Vector2 maxBounds = new Vector2(10f, 10f);

    private Vector2 _velocity;

    private void LateUpdate()
    {
        var roster = HeroRoster.Instance;
        if (roster == null) return;

        // 영웅이 없으면 현재 위치 유지
        if (!roster.TryGetCentroid(out Vector2 target)) return;

        if (useBounds)
        {
            target.x = Mathf.Clamp(target.x, minBounds.x, maxBounds.x);
            target.y = Mathf.Clamp(target.y, minBounds.y, maxBounds.y);
        }

        Vector2 current = transform.position;
        Vector2 next = Vector2.SmoothDamp(current, target, ref _velocity, smoothTime);
        transform.position = new Vector3(next.x, next.y, transform.position.z); // z는 유지
    }
}