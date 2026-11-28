using System.Windows;
using System.Windows.Threading;
using PdvLive.Core;
using PdvLive.Windows;
namespace PdvLive.App;
public partial class MainWindow : Window
{
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(750) };
    private string? folder;
    private FolderCount? snapshot;
    private bool scanning;
    private int generation;
    public MainWindow()
    {
        InitializeComponent();
        timer.Tick += async (_, _) => await Refresh();
        timer.Start();
        Closed += (_, _) => { timer.Stop(); generation++; };
    }
    private async void Choose(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog();
        if (dialog.ShowDialog() != true) return;
        folder = dialog.FolderName; generation++; snapshot = null;
        FolderLabel.Text = folder; CountLabel.Text = "— fotos"; Result.Text = "";
        await Refresh();
    }
    private async Task Refresh()
    {
        if (folder is not string path || scanning) return;
        int current = generation; scanning = true;
        try {
            var count = await Task.Run(() => FolderScanner.Scan(path));
            if (current != generation) return;
            snapshot = count; CountLabel.Text = $"{count.Files} fotos";
            Recalculate();
        } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) {
            if (current != generation) return;
            snapshot = null; Result.Text = ""; Status.Text = "Pasta indisponível; contagem anterior desatualizada.";
        } finally { scanning = false; }
    }
    private void InputChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) { if (IsLoaded) Recalculate(); }
    private void Recalculate()
    {
        if (snapshot is not { } s) return;
        Result.Text = "";
        if (s.SpecialMarkers) { Status.Text = "Marcadores especiais: conferir unidades reveladas."; return; }
        try {
            var q = Pricing.Calculate(s.Files, int.Parse(Package.Text), int.Parse(Bonus.Text), int.Parse(Courtesy.Text), int.Parse(Prior.Text), long.Parse(Balance.Text), long.Parse(Unit.Text));
            var culture = System.Globalization.CultureInfo.GetCultureInfo("pt-BR");
            Result.Text = $"{q.Extras} novas extras | {(q.DueCents / 100m).ToString("C", culture)}";
            Status.Text = "Simulação manual; confirme preço, saldo e condições no CRM.";
        } catch (Exception ex) when (ex is FormatException or OverflowException or ArgumentOutOfRangeException) {
            Status.Text = "Dados comerciais inválidos.";
        }
    }
}
