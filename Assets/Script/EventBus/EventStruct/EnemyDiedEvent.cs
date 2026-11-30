public readonly struct EnemyDiedEvent
{
    public readonly Enemy Enemy;
    public EnemyDiedEvent(Enemy enemy) => Enemy = enemy;
}