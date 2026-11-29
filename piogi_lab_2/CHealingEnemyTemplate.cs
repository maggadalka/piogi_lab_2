using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace piogi_lab_2
{
    // хилящийся противник
    public class CHealingEnemyTemplate : CEnemyTemplate
    {
        public double HealChance { get; set; }
        public int HealAmount { get; set; }

        public CHealingEnemyTemplate(string name, string iconName, int baseLife, double lifeModifier,
                                     int baseGold, double goldModifier, double spawnChance,
                                     double healChance, int healAmount)
            : base(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance)
        {
            HealChance = healChance;
            HealAmount = healAmount;
        }
    }
}