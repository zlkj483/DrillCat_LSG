using UnityEngine;
using UnityEngine.Pool;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifeTime = 2f;

    private IObjectPool<Projectile> _pool;
    private Vector2 _dir;
    private float _damage;
    private float _timer;
    private bool _released; // 같은 프레임 중복 반환 방지

    // 풀에서 생성될 때 한 번만 호출
    public void SetPool(IObjectPool<Projectile> pool) => _pool = pool;

    // 풀에서 꺼낼 때마다 호출
    public void Init(Vector2 dir, float damage)
    {
        _dir = dir.normalized;
        _damage = damage;
        _timer = 0f;
        _released = false;

        float angle = Mathf.Atan2(_dir.y, _dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Update()
    {
        if (_released) return;

        transform.position += (Vector3)(_dir * speed * Time.deltaTime);

        _timer += Time.deltaTime;

        if (_timer >= lifeTime)
            Release();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Debug.Log("공격 적중");
        if (_released) return;

        if (other.TryGetComponent(out IDamageable target))
        {
            target.TakeDamage(_damage);
            Debug.Log($"TakeDamage{_damage}");
            Release();
        }
    }

    private void Release()
    {
        if (_released) return;
        _released = true;

        if (_pool != null) _pool.Release(this);
        else
        {
            Destroy(gameObject);
            Debug.Log("단독배치 화살 파괴 풀링 실패");
        }// 풀 없이 단독 배치된 경우 안전장치
    }
}