using System.Diagnostics;
using System.IO;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Scarp.AutoFarm.Models;
using Scarp.AutoFarm.Services;

namespace Scarp.AutoFarm;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly Stopwatch _stopwatch = new();
    private readonly SessionStore _store = new();
    private readonly InventoryStore _inventoryStore = new();
    private readonly UpdateService _updateService = new();
    private readonly List<FarmSession> _sessions = [];
    private readonly List<InventoryItem> _inventory = [];
    private UpdateService.ReleaseInfo? _availableRelease;
    private DateTime _startedAt;
    private long _earned;
    private long _spent;
    private bool _running;
    private static readonly string CurrentVersion = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "0.2.0";

    public MainWindow()
    {
        InitializeComponent();
        CurrentVersionText.Text = $"Yüklü sürüm: v{CurrentVersion}";
        _timer.Tick += (_, _) => TimerText.Text = _stopwatch.Elapsed.ToString(@"hh\:mm\:ss");
        Loaded += async (_, _) =>
        {
            await LoadDataAsync();
            await CheckForUpdatesAsync(showNoUpdateMessage: false);
        };
    }

    private async Task LoadDataAsync()
    {
        _sessions.Clear();
        _sessions.AddRange(await _store.LoadAsync());
        _inventory.Clear();
        _inventory.AddRange(await _inventoryStore.LoadAsync());
        RefreshSummary();
        RefreshInventory();
    }

    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        if (_running) return;
        if (!TryReadYang(out _earned, out _spent))
        {
            MessageBox.Show("Yang alanlarına geçerli, sıfır veya pozitif tam sayı gir.", "SCARP AUTO FARM",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _startedAt = DateTime.Now;
        _stopwatch.Restart();
        _timer.Start();
        _running = true;
        StartButton.IsEnabled = false;
        StopButton.IsEnabled = true;
        SessionStatusText.Text = "Farm oturumu devam ediyor";
    }

    private async void StopButton_Click(object sender, RoutedEventArgs e)
    {
        if (!_running) return;
        _timer.Stop();
        _stopwatch.Stop();
        _running = false;

        if (!TryReadYang(out _earned, out _spent))
        {
            MessageBox.Show("Yang alanlarına geçerli, sıfır veya pozitif tam sayı gir.", "SCARP AUTO FARM",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            _timer.Start();
            _stopwatch.Start();
            _running = true;
            return;
        }

        var session = new FarmSession
        {
            StartedAt = _startedAt,
            EndedAt = DateTime.Now,
            Server = "TR Ezel",
            Character = CharacterBox.Text.Trim(),
            Area = AreaBox.Text.Trim(),
            YangEarned = _earned,
            YangSpent = _spent
        };

        _sessions.Insert(0, session);
        try { await _store.SaveAsync(_sessions); }
        catch (IOException ex)
        {
            MessageBox.Show($"Oturum belleğe eklendi ancak diske kaydedilemedi:\n{ex.Message}",
                "Kayıt hatası", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        StartButton.IsEnabled = true;
        StopButton.IsEnabled = false;
        SessionStatusText.Text = "Oturum kaydedildi";
        RefreshSummary();
    }

    private void UpdateEarnings_Click(object sender, RoutedEventArgs e)
    {
        if (!TryReadYang(out _earned, out _spent))
        {
            MessageBox.Show("Lütfen geçerli, sıfır veya pozitif tam sayılar gir.", "Geçersiz değer",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        NetYangText.Text = (_earned - _spent).ToString("N0", CultureInfo.GetCultureInfo("tr-TR"));
    }

    private bool TryReadYang(out long earned, out long spent)
    {
        earned = 0;
        spent = 0;
        var culture = CultureInfo.GetCultureInfo("tr-TR");
        return long.TryParse(EarnedBox.Text, NumberStyles.Integer, culture, out earned)
            && earned >= 0
            && long.TryParse(SpentBox.Text, NumberStyles.Integer, culture, out spent)
            && spent >= 0;
    }

    private async void AddInventoryItem_Click(object sender, RoutedEventArgs e)
    {
        var name = ItemNameBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(name)
            || !int.TryParse(ItemQuantityBox.Text, out var quantity) || quantity < 0
            || !int.TryParse(ItemMinimumBox.Text, out var minimum) || minimum < 0)
        {
            MessageBox.Show("Eşya adı, miktar ve minimum seviye alanlarını kontrol et.", "Geçersiz envanter kaydı",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var item = _inventory.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.CurrentCultureIgnoreCase));
        if (item is null)
        {
            item = new InventoryItem { Name = name };
            _inventory.Add(item);
        }
        item.Quantity = quantity;
        item.MinimumQuantity = minimum;
        item.IsPotion = ItemTypeBox.SelectedIndex == 1;

        try
        {
            await _inventoryStore.SaveAsync(_inventory);
            RefreshInventory();
            ItemNameBox.Clear();
        }
        catch (IOException ex)
        {
            MessageBox.Show($"Envanter kaydedilemedi: {ex.Message}", "Kayıt hatası",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void RefreshInventory()
    {
        if (_inventory.Count == 0)
        {
            InventoryText.Text = "Henüz envanter kaydı yok.";
            return;
        }

        InventoryText.Text = string.Join(Environment.NewLine, _inventory
            .OrderBy(x => x.Quantity <= x.MinimumQuantity ? 0 : 1)
            .Select(x => $"{(x.Quantity <= x.MinimumQuantity ? "⚠ " : "• ")}{x.Name} — {x.Quantity:N0} adet"
                + (x.IsPotion ? "  [İKSİR]" : "")
                + (x.Quantity <= x.MinimumQuantity ? $"  • KRİTİK (min. {x.MinimumQuantity})" : "")));
    }

    private async void CheckUpdates_Click(object sender, RoutedEventArgs e)
        => await CheckForUpdatesAsync(showNoUpdateMessage: true);

    private async Task CheckForUpdatesAsync(bool showNoUpdateMessage)
    {
        CheckUpdateButton.IsEnabled = false;
        InstallUpdateButton.IsEnabled = false;
        UpdateStatusText.Text = "GitHub sürümü kontrol ediliyor...";
        try
        {
            var release = await _updateService.CheckAsync();
            if (release is null)
            {
                _availableRelease = null;
                UpdateStatusText.Text = "Henüz yayınlanmış bir sürüm yok. Yeni sürüm yayınlandığında burada görünecek.";
                return;
            }

            var latest = release.TagName.TrimStart('v', 'V');
            if (Version.TryParse(latest, out var latestVersion)
                && Version.TryParse(CurrentVersion, out var installedVersion)
                && latestVersion > installedVersion)
            {
                _availableRelease = release;
                UpdateStatusText.Text = $"Yeni sürüm bulundu: {release.TagName}\n{release.Body}";
                InstallUpdateButton.IsEnabled = true;
            }
            else
            {
                _availableRelease = null;
                UpdateStatusText.Text = showNoUpdateMessage
                    ? $"Uygulama güncel. Son yayın: {release.TagName}"
                    : $"Güncel • Son yayın: {release.TagName}";
            }
        }
        catch (Exception ex)
        {
            UpdateStatusText.Text = $"Güncelleme kontrol edilemedi: {ex.Message}";
        }
        finally { CheckUpdateButton.IsEnabled = true; }
    }

    private async void InstallUpdate_Click(object sender, RoutedEventArgs e)
    {
        if (_availableRelease is null) return;
        var answer = MessageBox.Show(
            $"{_availableRelease.TagName} sürümü indirilecek. Uygulama kapanıp güncellendikten sonra yeniden açılacak. Devam edilsin mi?",
            "SCARP AUTO FARM güncellemesi", MessageBoxButton.YesNo, MessageBoxImage.Information);
        if (answer != MessageBoxResult.Yes) return;

        CheckUpdateButton.IsEnabled = false;
        InstallUpdateButton.IsEnabled = false;
        UpdateStatusText.Text = "Güncelleme paketi indiriliyor ve doğrulanıyor...";
        try
        {
            await _updateService.InstallAsync(_availableRelease, CurrentVersion, Environment.ProcessId);
            Application.Current.Shutdown();
        }
        catch (Exception ex)
        {
            UpdateStatusText.Text = $"Güncelleme başlatılamadı: {ex.Message}";
            CheckUpdateButton.IsEnabled = true;
        }
    }

    private void RefreshSummary()
    {
        var culture = CultureInfo.GetCultureInfo("tr-TR");
        var totalNet = _sessions.Sum(x => x.NetYang);
        NetYangText.Text = totalNet.ToString("N0", culture);
        TodayNetText.Text = _sessions.Where(x => x.StartedAt.Date == DateTime.Today).Sum(x => x.NetYang).ToString("N0", culture);
        WeekNetText.Text = _sessions.Where(x => x.StartedAt >= DateTime.Today.AddDays(-6)).Sum(x => x.NetYang).ToString("N0", culture);
        SessionCountText.Text = _sessions.Count.ToString(CultureInfo.GetCultureInfo("tr-TR"));
        HistoryText.Text = _sessions.Count == 0
            ? "Henüz kayıt yok."
            : string.Join(Environment.NewLine, _sessions.Take(5).Select(x =>
                $"{x.StartedAt:dd.MM.yyyy HH:mm}  •  {x.Duration:hh\\:mm\\:ss}  •  {x.NetYang:N0} Yang  •  {x.Area}"));
    }
}
