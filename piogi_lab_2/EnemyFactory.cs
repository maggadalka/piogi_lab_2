using System;
using System.Linq;
using System.Reflection;

namespace piogi_lab_2
{
    public static class EnemyFactory
    {
        public static IEnemy CreateEnemy(CEnemyTemplate template, int wave)
        {
            // Расчёт здоровья и золота с учётом волны
            long baseHealth = template.BaseLife;
            long healthBonus = (long)(baseHealth * 0.4 * (wave - 1));
            long finalHealth = baseHealth + healthBonus;
            if (finalHealth < 1) finalHealth = 1;

            long baseGold = template.BaseGold;
            long goldBonus = (long)(baseGold * 0.3 * (wave - 1));
            long finalGold = baseGold + goldBonus;

            var maxHealth = new BigNumber(finalHealth);
            var gold = new BigNumber(finalGold);

            // Имя класса врага = имя шаблона без суффикса "Template"
            // CNormalEnemyTemplate -> CNormalEnemy
            // CArmoredEnemyTemplate -> CArmoredEnemy
            // CHealingEnemyTemplate -> CHealingEnemy
            string typeName = template.GetType().Name.Replace("Template", "");

            // Рефлексия: ищем класс по имени
            Type type = Assembly.GetExecutingAssembly()
                .GetTypes()
                .FirstOrDefault(t => t.Name == typeName);

            if (type == null)
                throw new NotSupportedException($"Unknown enemy type: {typeName}");

            // Собираем параметры под конкретный тип
            object[] args;
            if (template is CArmoredEnemyTemplate armored)
                args = new object[] { template.Name, maxHealth, gold, armored.Armor };
            else if (template is CHealingEnemyTemplate healing)
                args = new object[] { template.Name, maxHealth, gold, healing.HealChance, healing.HealAmount };
            else
                args = new object[] { template.Name, maxHealth, gold };

            // Создаём экземпляр через рефлексию
            return (IEnemy)Activator.CreateInstance(type, args);
        }
    }
}