using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Threading;
using Scarp.AutoFarm.Models;
using Scarp.AutoFarm.Services;

namespace Scarp.AutoFarm;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly Stopwatch _stopwatch = new();
    private readonly SessionStore _store = new();
    private readonly List<FarmSession> _sessions = [];
    private DateTime _startedAt;
    private long _earned;
    private long _spent;
    private bool _running;

    public MainWindow()
    {
        InitializeComponent();
        _timer.Tick += (_, _) => TimerText.Text = _stopwatch.Elapsed.ToString(@"hh:mm:ss");
        Loaded += async (_, _) => await LoadHistoryAsync();
    }

    private async Task LoadHistoryAsync()
    {
        _sessions.Clear();
        _sessions.AddRange(await _store.LoadAsync());
        RefreshSummary();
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
        try
        {
            await _store.SaveAsync(_sessions);
        }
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

    private void RefreshSummary()
    {
        var totalNet = _sessions.Sum(x => x.NetYang);
        NetYangText.Text = totalNet.ToString("N0", CultureInfo.GetCultureInfo("tr-TR"));
        SessionCountText.Text = _sessions.Count.ToString(CultureInfo.GetCultureInfo("tr-TR"));
        HistoryText.Text = _sessions.Count == 0
            ? "Henüz kayıt yok."
            : string.Join(Environment.NewLine, _sessions.Take(5).Select(x =>
                $"{x.StartedAt:dd.MM.yyyy HH:mm}  •  {x.Duration:hh\:mm\:ss}  •  {x.NetYang:N0} Yang  •  {x.Area}"));
    }
}
