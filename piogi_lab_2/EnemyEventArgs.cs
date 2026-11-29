using System;

namespace piogi_lab_2
{
    // Смена / появление противника
    public delegate void EnemyChangedEvent(object sender, EnemyChangedEventArgs e);

    public class EnemyChangedEventArgs : EventArgs
    {
        public IEnemy Enemy { get; private set; }
        public CEnemyTemplate Template { get; private set; }

        public EnemyChangedEventArgs(IEnemy enemy, CEnemyTemplate template)
        {
            Enemy = enemy;
            Template = template;
        }
    }

    // Противник получил урон (или HP изменилось после TakeDamage)
    public delegate void EnemyDamagedEvent(object sender, EnemyDamagedEventArgs e);

    public class EnemyDamagedEventArgs : EventArgs
    {
        public IEnemy Enemy { get; private set; }

        public EnemyDamagedEventArgs(IEnemy enemy)
        {
            Enemy = enemy;
        }
    }
}
