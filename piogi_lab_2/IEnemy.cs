namespace piogi_lab_2
{
    public interface IEnemy
    {
        string Name { get; }
        BigNumber MaxHealth { get; }
        BigNumber CurrentHealth { get; }
        BigNumber RewardGold { get; }

        // UI подписывается и обновляет полоску HP, не залезая в TakeDamage
        event EnemyDamagedEvent Damaged;

        void TakeDamage(BigNumber damage);
        bool IsDead();
    }
}
