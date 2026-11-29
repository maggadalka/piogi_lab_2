using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace piogi_lab_2
{
    public partial class GameWindow : Window
    {
        private Player player;
        private IEnemy currentEnemy;
        private List<CEnemyTemplate> templates;
        private string iconsFolderPath;
        private int currentWave = 1;
        private Random rnd = new Random();

        // Таймер для перезарядки, сфер и бонусов
        private DispatcherTimer timer;
        private const double TickSeconds = 0.1;

        // Контроллер бонусных сфер и активных бонусов
        private CController sphereController;

        private readonly ISaveList<Player> _playerSaver = new PlayerSaver();

        // Появление / замена противника — окно само подписывается в конструкторе
        public event EnemyChangedEvent EnemyChanged;

        public GameWindow(List<CEnemyTemplate> loadedTemplates, string iconsPath)
        {
            InitializeComponent();

            templates = loadedTemplates;
            iconsFolderPath = iconsPath;

            player = new Player();

            UpgradeBtn.Click += UpgradeBtn_Click;
            CooldownUpgradeBtn.Click += CooldownUpgradeBtn_Click;

            // Сфера "мгновенное золото" даёт столько же золота, сколько текущий враг
            sphereController = new CController(
                2.5,
                new Size(SphereLayer.ActualWidth, SphereLayer.ActualHeight),
                () => currentEnemy != null ? currentEnemy.RewardGold : new BigNumber(1));

            // Подписки на события — в конструкторе (критерий лабы)
            sphereController.addObject += AddObjectInScene;
            sphereController.removeObject += RemoveObjectFromScene;
            EnemyChanged += OnEnemyChanged;

            // размер слоя известен только после отрисовки и может меняться
            SphereLayer.SizeChanged += (s, e) =>
                sphereController.setSceneSize(new Size(SphereLayer.ActualWidth, SphereLayer.ActualHeight));

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(TickSeconds);
            timer.Tick += Timer_Tick;
            timer.Start();
            Closed += (s, e) => timer.Stop();

            SpawnNewEnemy();

            UpdateUI();
        }

        // --- обработчики событий сфер ---

        private void AddObjectInScene(object sender, CControllerEventArgs e)
        {
            SphereLayer.Children.Add(e.sprite);
        }

        private void RemoveObjectFromScene(object sender, CControllerEventArgs e)
        {
            SphereLayer.Children.Remove(e.sprite);
        }

        // --- обработчик смены противника ---

        private void OnEnemyChanged(object sender, EnemyChangedEventArgs e)
        {
            // отписка от предыдущего врага, чтобы обработчики не копились
            if (currentEnemy != null)
                currentEnemy.Damaged -= OnEnemyDamaged;

            currentEnemy = e.Enemy;

            if (currentEnemy != null)
                currentEnemy.Damaged += OnEnemyDamaged;

            EnemyNameText.Text = currentEnemy != null ? currentEnemy.Name : "";

            try
            {
                if (e.Template != null && !string.IsNullOrEmpty(iconsFolderPath))
                {
                    string imagePath = IconPaths.ResolveIconFile(iconsFolderPath, e.Template.IconName);
                    EnemyImage.Source = imagePath != null
                        ? new BitmapImage(new Uri(imagePath))
                        : null;
                }
            }
            catch
            {
                EnemyImage.Source = null;
            }

            UpdateHealthUI();
            UpdateEnemyStatsUI();
        }

        // --- обработчик урона ---

        private void OnEnemyDamaged(object sender, EnemyDamagedEventArgs e)
        {
            UpdateHealthUI();
        }

        private void UpdateHealthUI()
        {
            if (currentEnemy == null)
                return;

            HealthText.Text = $"{currentEnemy.CurrentHealth} / {currentEnemy.MaxHealth}";

            HealthBar.Minimum = 0;
            HealthBar.Maximum = 100;

            try
            {
                if (double.TryParse(currentEnemy.CurrentHealth.ToString(), out double currentHP) &&
                    double.TryParse(currentEnemy.MaxHealth.ToString(), out double maxHP))
                {
                    if (maxHP > 0)
                        HealthBar.Value = (currentHP / maxHP) * 100;
                }
            }
            catch
            {
                HealthBar.Value = 0;
            }
        }

        // Статы противника внизу формы (не прыгают при бонусах сфер)
        private void UpdateEnemyStatsUI()
        {
            if (currentEnemy == null)
            {
                EnemyStatsText.Text = "ХП: —";
                return;
            }

            var parts = new StringBuilder();
            parts.Append($"ХП: {currentEnemy.MaxHealth}");

            if (currentEnemy is CArmoredEnemy armored)
                parts.Append($"   |   Броня: {armored.Armor:0.#}%");
            else if (currentEnemy is CHealingEnemy healing)
                parts.Append($"   |   Лечение: {healing.HealAmount} (шанс {healing.HealChance:0.##})");
            else
                parts.Append("   |   Тип: обычный");

            EnemyStatsText.Text = parts.ToString();
        }

        // тик таймера: перезарядка, сферы, активные бонусы
        private void Timer_Tick(object sender, EventArgs e)
        {
            player.update(TickSeconds);
            sphereController.update(TickSeconds, player);
            UpdateTimedUI();
        }

        // клик по слою со сферами
        private void SphereLayer_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sphereController.handleClick(player, e.GetPosition(SphereLayer)))
            {
                // сфера могла поменять золото или урон
                UpdateUI();
            }
        }

        private void SpawnNewEnemy()
        {
            if (templates == null || templates.Count == 0)
            {
                MessageBox.Show("Список врагов пуст! Загрузите шаблоны в редакторе.");
                this.Close();
                return;
            }

            // Считаем общую сумму шансов
            double totalChance = 0;
            foreach (var t in templates)
            {
                if (t.SpawnChance > 0) totalChance += t.SpawnChance;
            }

            CEnemyTemplate selectedTemplate;

            if (totalChance <= 0)
            {
                selectedTemplate = templates[rnd.Next(templates.Count)];
            }
            else
            {
                double randomValue = rnd.NextDouble() * totalChance;
                double currentSum = 0;
                selectedTemplate = templates[0];

                foreach (var template in templates)
                {
                    if (template.SpawnChance <= 0) continue;

                    currentSum += template.SpawnChance;
                    if (randomValue <= currentSum)
                    {
                        selectedTemplate = template;
                        break;
                    }
                }
            }

            IEnemy newEnemy = EnemyFactory.CreateEnemy(selectedTemplate, currentWave);

            // UI обновляется через обработчик, а не прямым вызовом UpdateEnemyVisuals
            EnemyChanged?.Invoke(this, new EnemyChangedEventArgs(newEnemy, selectedTemplate));
        }

        // клик по врагу
        private void EnemyImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (currentEnemy == null)
            {
                MessageBox.Show("Враг равен null!");
                return;
            }

            // перезарядка ещё идёт — клик игнорируется
            if (!player.Cooldown.IsReady)
                return;

            // урон с учётом активных бонусов;
            // полоска HP обновится через событие Damaged
            currentEnemy.TakeDamage(player.EffectiveDamage);

            // после удара запускаем перезарядку заново
            player.Cooldown.Reset();

            if (currentEnemy.IsDead())
            {
                player.AddGold(currentEnemy.RewardGold);
                currentWave++;
                SpawnNewEnemy();
            }

            UpdateUI();
        }

        // покупка улучшения
        private void UpgradeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (player.TryUpgrade())
            {
                UpdateUI();
            }
            else
            {
                MessageBox.Show("Недостаточно золота!");
            }
        }

        // покупка улучшения перезарядки
        private void CooldownUpgradeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!player.Cooldown.CanReduce)
            {
                MessageBox.Show("Перезарядка уже минимальна!");
                return;
            }

            if (player.TryUpgradeCooldown())
            {
                UpdateUI();
            }
            else
            {
                MessageBox.Show("Недостаточно золота!");
            }
        }

        // то, что меняется каждый тик таймера
        private void UpdateTimedUI()
        {
            CooldownBar.Value = player.Cooldown.Progress;
            CooldownText.Text = $"Перезарядка: {player.Cooldown.Duration:0.00} с";

            // бонусы сфер — вверху, в зарезервированной полосе
            StringBuilder sb = new StringBuilder();
            foreach (CActiveBonus bonus in sphereController.ActiveBonuses)
            {
                if (sb.Length > 0) sb.Append("   ·   ");
                sb.Append($"{bonus.Name} ({bonus.TimeLeft:0.0} с)");
            }
            BonusesText.Text = sb.Length > 0 ? sb.ToString() : "Нет активных бонусов";

            // урон мог измениться из-за бонуса
            DamageText.Text = player.EffectiveDamage.ToString();
        }

        // обновление интерфейса (золото, кнопки; HP — через события)
        private void UpdateUI()
        {
            GoldText.Text = player.Gold.ToString();
            DamageText.Text = player.EffectiveDamage.ToString();

            UpdateHealthUI();
            UpdateEnemyStatsUI();

            UpgradeBtn.Content = $"Улучшить урон (Цена: {player.UpgradeCost})";

            if (player.Cooldown.CanReduce)
                CooldownUpgradeBtn.Content = $"Быстрее клики (Цена: {player.CooldownUpgradeCost})";
            else
                CooldownUpgradeBtn.Content = "Перезарядка минимальна";

            UpdateTimedUI();
        }

        private void SaveProgressBtn_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.DefaultExt = "json";
            dlg.Filter = "JSON files (*.json)|*.json";
            dlg.FileName = "player_save.json";

            if (dlg.ShowDialog() == true)
            {
                _playerSaver.Save(player, dlg.FileName);
                MessageBox.Show("Прогресс сохранён!");
            }
        }

        private void LoadProgressBtn_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.DefaultExt = "json";
            dlg.Filter = "JSON files (*.json)|*.json";

            if (dlg.ShowDialog() == true)
            {
                player = _playerSaver.Load(dlg.FileName);
                UpdateUI();
                MessageBox.Show("Прогресс загружен!");
            }
        }
    }
}
