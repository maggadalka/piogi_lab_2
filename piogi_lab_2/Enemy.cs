namespace piogi_lab_2
{
    public abstract class CEnemy : IEnemy
    {
        public string Name { get; private set; }
        public BigNumber MaxHealth { get; private set; }
        public BigNumber CurrentHealth { get; protected set; }
        public BigNumber RewardGold { get; private set; }

        public event EnemyDamagedEvent Damaged;

        protected CEnemy(string name, BigNumber maxHealth, BigNumber gold)
        {
            Name = name;
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
            RewardGold = gold;
        }

        public virtual void TakeDamage(BigNumber damage)
        {
            CurrentHealth = CurrentHealth - damage;
            if (CurrentHealth < new BigNumber(0))
                CurrentHealth = new BigNumber(0);

            OnDamaged();
        }

        // Вызов события: ?. чтобы не упасть, если подписчиков нет
        protected void OnDamaged()
        {
            Damaged?.Invoke(this, new EnemyDamagedEventArgs(this));
        }

        public bool IsDead()
        {
            return CurrentHealth <= new BigNumber(0);
        }
    }
}
