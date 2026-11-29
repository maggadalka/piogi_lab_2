using System;
using System.Collections.Generic;
using System.Linq;

namespace piogi_lab_2
{
    public class CEnemyTemplateList
    {
        private List<CEnemyTemplate> enemies;

        // Сохранение/загрузка через интерфейс
        private readonly ISaveList<List<CEnemyTemplate>> _serializer = new JsonEnemySaver();

        public CEnemyTemplateList()
        {
            enemies = new List<CEnemyTemplate>();
        }

        // Обычный
        public void AddEnemy(string name, string iconName, int baseLife, double lifeModifier,
                             int baseGold, double goldModifier, double spawnChance)
        {
            enemies.Add(new CNormalEnemyTemplate(name, iconName, baseLife, lifeModifier,
                                                  baseGold, goldModifier, spawnChance));
        }

        // Бронированный
        public void AddArmoredEnemy(string name, string iconName, int baseLife, double lifeModifier,
                                    int baseGold, double goldModifier, double spawnChance, double armor)
        {
            enemies.Add(new CArmoredEnemyTemplate(name, iconName, baseLife, lifeModifier,
                                                   baseGold, goldModifier, spawnChance, armor));
        }

        // Лечащийся
        public void AddHealingEnemy(string name, string iconName, int baseLife, double lifeModifier,
                                    int baseGold, double goldModifier, double spawnChance,
                                    double healChance, int healAmount)
        {
            enemies.Add(new CHealingEnemyTemplate(name, iconName, baseLife, lifeModifier,
                                                   baseGold, goldModifier, spawnChance,
                                                   healChance, healAmount));
        }

        public CEnemyTemplate GetEnemyByName(string name)
        {
            return enemies.FirstOrDefault(e => e.Name == name);
        }

        public CEnemyTemplate GetEnemyByIndex(int id)
        {
            if (id < 0 || id >= enemies.Count) return null;
            return enemies[id];
        }

        public void DeleteEnemyByName(string name)
        {
            var enemy = GetEnemyByName(name);
            if (enemy != null) enemies.Remove(enemy);
        }

        public void DeleteEnemyByIndex(int id)
        {
            if (id >= 0 && id < enemies.Count)
                enemies.RemoveAt(id);
        }

        public List<string> GetListOfEnemyNames()
        {
            return enemies.Select(e => e.Name).ToList();
        }

        public int Count => enemies.Count;

        public void SaveToJson(string path)
        {
            _serializer.Save(enemies, path);
        }

        public void LoadFromJson(string path)
        {
            enemies = _serializer.Load(path);
        }

        public void UpdateEnemy(string oldName, string newName, string iconName,
                                int baseLife, double lifeModifier,
                                int baseGold, double goldModifier, double spawnChance)
        {
            var oldEnemy = GetEnemyByName(oldName);
            if (oldEnemy == null) return;

            enemies.Remove(oldEnemy);
            enemies.Add(new CNormalEnemyTemplate(newName, iconName, baseLife, lifeModifier,
                                                  baseGold, goldModifier, spawnChance));
        }

        public List<CEnemyTemplate> GetAllTemplates()
        {
            return new List<CEnemyTemplate>(enemies);
        }
    }
}