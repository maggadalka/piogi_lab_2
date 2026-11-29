using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace piogi_lab_2
{
    public interface IEnemy
    {
        string Name { get; }
        BigNumber MaxHealth { get; }
        BigNumber CurrentHealth { get; }
        BigNumber RewardGold { get; }
        void TakeDamage(BigNumber damage);
        bool IsDead();
    }
}
