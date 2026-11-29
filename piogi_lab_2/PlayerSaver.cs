using System.IO;
using System.Text.Json;

namespace piogi_lab_2
{
    // ISaveList<Player> для сохранения прогресса игрока
    public class PlayerSaver : ISaveList<Player>
    {
        private readonly JsonSerializerOptions _options;

        // DTO: цены и BigNumber сохраняются явно строками
        private class PlayerSaveData
        {
            public int Lvl { get; set; }
            public string Gold { get; set; }
            public string Damage { get; set; }
            public string UpgradeCost { get; set; }
            public double DamageModifier { get; set; }
            public double UpgradeModifier { get; set; }
            public double CooldownBaseDuration { get; set; }
            public string CooldownUpgradeCost { get; set; }
        }

        public PlayerSaver()
        {
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters = { new BigNumberJsonConverter() }
            };
        }

        public Player Load(string path)
        {
            if (!File.Exists(path))
                return new Player();

            string json = File.ReadAllText(path);
            PlayerSaveData data = JsonSerializer.Deserialize<PlayerSaveData>(json, _options);
            if (data == null)
                return new Player();

            Player player = new Player();
            player.ApplySave(
                data.Lvl > 0 ? data.Lvl : 1,
                ParseOrDefault(data.Gold, 0),
                ParseOrDefault(data.Damage, 1),
                ParseOrDefault(data.UpgradeCost, 10),
                data.DamageModifier > 0 ? data.DamageModifier : 1.2,
                data.UpgradeModifier > 0 ? data.UpgradeModifier : 1.5,
                data.CooldownBaseDuration > 0 ? data.CooldownBaseDuration : 0.5,
                ParseOrDefault(data.CooldownUpgradeCost, 20));
            return player;
        }

        public void Save(Player data, string path)
        {
            var save = new PlayerSaveData
            {
                Lvl = data.Lvl,
                Gold = data.Gold.ToString(),
                Damage = data.Damage.ToString(),
                UpgradeCost = data.UpgradeCost.ToString(),
                DamageModifier = data.DamageModifier,
                UpgradeModifier = data.UpgradeModifier,
                CooldownBaseDuration = data.Cooldown.BaseDuration,
                CooldownUpgradeCost = data.CooldownUpgradeCost.ToString()
            };

            string json = JsonSerializer.Serialize(save, _options);
            File.WriteAllText(path, json);
        }

        private static BigNumber ParseOrDefault(string text, long fallback)
        {
            if (string.IsNullOrWhiteSpace(text) || text == "{}")
                return new BigNumber(fallback);

            try
            {
                return BigNumber.Parse(text);
            }
            catch
            {
                return new BigNumber(fallback);
            }
        }
    }
}
