using System;

namespace piogi_lab_2
{
    public class CHealingEnemy : CEnemy
    {
        public double HealChance { get; private set; }
        public int HealAmount { get; private set; }
        private Random _random = new Random();

        public CHealingEnemy(string name, BigNumber maxHealth, BigNumber gold,
                             double healChance, int healAmount)
            : base(name, maxHealth, gold)
        {
            HealChance = healChance;
            HealAmount = healAmount;
        }

        public override void TakeDamage(BigNumber damage)
        {
            if (_random.NextDouble() < HealChance)
            {
                // Враг лечится вместо получения урона
                CurrentHealth = CurrentHealth + new BigNumber(HealAmount);
                if (CurrentHealth > MaxHealth)
                    CurrentHealth = MaxHealth;
                OnDamaged(); // HP изменилось — уведомляем UI через событие
            }
            else
            {
                base.TakeDamage(damage);
            }
        }
    }
}