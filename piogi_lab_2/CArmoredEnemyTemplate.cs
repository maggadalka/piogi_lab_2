using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace piogi_lab_2
{
    // бронированный противник
    public class CArmoredEnemyTemplate : CEnemyTemplate
    {
        public double Armor { get; set; }

        public CArmoredEnemyTemplate(string name, string iconName, int baseLife, double lifeModifier,
                                     int baseGold, double goldModifier, double spawnChance, double armor)
            : base(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance)
        {
            Armor = armor;
        }
    }
}