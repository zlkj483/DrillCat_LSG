using UnityEngine;

[CreateAssetMenu(fileName = "EnemyDataSO", menuName = "Data/Enemy")]
public class EnemyDataSO : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private int id;
    [SerializeField] private string displayName;

    [Header("Stats")]
    [SerializeField] private float baseHp = 100f;
    [SerializeField] private float defense;

    [Header("Rewards")]
    [SerializeField] private int rewardGold;
    [SerializeField] private int rewardExp;

    public int Id => id;
    public string DisplayName => displayName;
    public float BaseHp => baseHp;
    public float Defense => defense;
    public int RewardGold => rewardGold;
    public int RewardExp => rewardExp;
}