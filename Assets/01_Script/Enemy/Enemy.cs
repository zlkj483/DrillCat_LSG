using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] private EnemyDataSO data;

    public EnemyDataSO Data => data;
    public float CurrentHp { get; private set; }
    public bool IsDead => CurrentHp <= 0f;

    private void OnEnable()
    {
        ResetHp();
       StageEnemyManager.Instance?.Register(this);
    }

    private void OnDisable()
    {
        StageEnemyManager.Instance?.Unregister(this);
    }

    // 스포너가 데이터를 주입해야 하는 경우 (프리팹에 직접 넣었다면 호출 불필요)
    public void Init(EnemyDataSO newData)
    {
        data = newData;
        ResetHp();
    }

    private void ResetHp()
    {
        CurrentHp = data != null ? data.BaseHp : 0f;
    }

    public void TakeDamage(float damage)
    {
        if (IsDead) return; // 같은 프레임에 여러 발이 맞아도 사망 처리는 한 번만

        float defense = data != null ? data.Defense : 0f;
        float finalDamage = damage * (100f / (100f + defense)); // 비율 감소 방식

        CurrentHp -= finalDamage;
        Debug.Log($"[Enemy] Take Damage. Current HP = {CurrentHp}");

        if (CurrentHp <= 0f)
        {
            CurrentHp = 0f;
            Die();
        }
    }

    private void Die()
    {
        EventBus.Publish(new EnemyDiedEvent(this)); // 보상 등은 구독자가 처리
        gameObject.SetActive(false); // 적 풀링을 도입하면 풀 반환으로 교체
    }
}