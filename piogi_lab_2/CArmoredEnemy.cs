using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace piogi_lab_2
{
    public class CArmoredEnemy : CEnemy
    {
        public double Armor { get; private set; }

        public CArmoredEnemy(string name, BigNumber maxHealth, BigNumber gold, double armor)
            : base(name, maxHealth, gold)
        {
            Armor = armor;
        }

        public override void TakeDamage(BigNumber damage)
        {
            int keep = 100 - (int)Armor;
            if (keep <= 0) return;
            BigNumber reduced = (damage * keep) / 100;
            base.TakeDamage(reduced);
        }
    }
}
