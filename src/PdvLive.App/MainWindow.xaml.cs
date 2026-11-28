using System.Windows;
using System.Windows.Threading;
using PdvLive.Core;
using PdvLive.Windows;
namespace PdvLive.App;
public partial class MainWindow : Window
{
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(100) };
    private FolderMonitor? monitor;
    private FolderReading? lastReading;
    private FolderCount? snapshot;
    private int? initial;
    private bool stale = true;
    private string? path;
    private Task? retired;
    private DwmPreview? preview;
    private int ticks;
    private DateTimeOffset requestedAfter;
    public MainWindow()
    {
        InitializeComponent();
        timer.Tick += (_, _) => Poll();
        timer.Start();
        Closed += (_, _) => { timer.Stop(); ClearSession(); };
    }
    private void Choose(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog();
        if (dialog.ShowDialog() != true) return;
        if (retired is { IsCompleted: false }) { Status.Text = "A leitura anterior ainda está encerrando. Aguarde a unidade responder."; return; }
        if (path is not null && MessageBox.Show(this, "Encerrar a sessão atual e limpar seus valores?", "Nova seleção", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        ClearSession(); path = dialog.FolderName; FolderLabel.Text = path;
        monitor = new FolderMonitor(path); SessionStatus.Text = "Preparando seleção"; Status.Text = "Lendo pasta…";
    }
    private void EndSession(object sender, RoutedEventArgs e) { if (path is not null && MessageBox.Show(this, "Encerrar a seleção e limpar os valores locais?", "Encerrar", MessageBoxButton.YesNo) == MessageBoxResult.Yes) ClearSession(); }
    private void Rescan(object sender, RoutedEventArgs e)
    {
        if (path is null) return;
        if (retired is { IsCompleted: false }) { Status.Text = "Leitura anterior ainda encerrando."; return; }
        requestedAfter = DateTimeOffset.UtcNow; stale = true; Recalculate();
        monitor?.RequestRescan();
    }
    private void RetireMonitor() { if (monitor is not null) { monitor.Dispose(); retired = monitor.Completion; monitor = null; } }
    private void ClearSession()
    {
        RetireMonitor(); ClosePreview(); path = null; lastReading = null; snapshot = null; initial = null; stale = true; requestedAfter = default;
        FolderLabel.Text = "Nenhuma pasta vinculada"; FolderInfo.Text = "Selecione a pasta de trabalho, não a pasta de originais.";
        SessionStatus.Text = "Sem seleção ativa"; CountLabel.Text = InitialLabel.Text = RemovedLabel.Text = "—";
        ViewerList.ItemsSource = null; PackageChoice.SelectedIndex = -1; Package.Clear(); Balance.Clear(); Unit.Clear(); Bonus.Text = Courtesy.Text = Prior.Text = Pix.Text = "0"; Minimum.Clear(); NormalCredit.IsChecked = SpecialCredit.IsChecked = false;
        ClearQuote(); Status.Text = "Escolha uma pasta para iniciar.";
    }
    private void Poll()
    {
        if (monitor is null) return;
        var read = monitor.Reading;
        bool newStale = !read.Valid || read.ObservedAt < requestedAfter || DateTimeOffset.UtcNow - read.ObservedAt > TimeSpan.FromSeconds(7);
        if (!ReferenceEquals(read, lastReading) || newStale != stale) {
            lastReading = read; stale = newStale;
            snapshot = read.Count ?? snapshot;
            if (!stale && snapshot is not null) initial ??= snapshot.Files;
            CountLabel.Text = snapshot is null ? "—" : snapshot.Files.ToString();
            InitialLabel.Text = initial?.ToString() ?? "—";
            RemovedLabel.Text = initial is int i && snapshot is { } s ? (i - s.Files).ToString() : "—";
            SessionStatus.Text = stale ? "Contagem indisponível / aguardando" : "Seleção ativa";
            FolderInfo.Text = stale ? "Última contagem desatualizada; orçamento bloqueado." : read.WatcherActive ? "Eventos + reconciliação • " + read.ObservedAt.LocalDateTime.ToString("HH:mm:ss") : "Reconciliação periódica • watcher indisponível";
            if (stale) ClosePreview();
            Recalculate();
        }
        if (++ticks % 5 == 0 && preview is not null) {
            if (!preview.Update(this, PreviewArea)) { ClosePreview(); PreviewStatus.Text = "Janela indisponível; selecione novamente."; }
        }
    }
    private void PackageChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (!IsLoaded) return;
        int index = PackageChoice.SelectedIndex;
        if (index >= 0 && index < 3) Package.Text = new[] {"4","20","35"}[index];
        else Package.Clear();
        Package.IsReadOnly = index >= 0 && index < 3;
        NormalCredit.IsChecked = false; SpecialCredit.IsChecked = false;
        Recalculate();
    }
    private void InputChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) { if (IsLoaded) Recalculate(); }
    private void PolicyChanged(object sender, RoutedEventArgs e) { if (IsLoaded) Recalculate(); }
    private void ClearQuote() { QuotaLabel.Text = ExtraLabel.Text = Result.Text = "—"; AdditionalLabel.Text = "Novos adicionais: —"; QuotaHint.Text = ""; InstallmentsLabel.Text = "Sem orçamento válido."; }
    private void Recalculate()
    {
        ClearQuote();
        if (stale || snapshot is not { } s) { Status.Text = path is null ? "Escolha uma pasta para iniciar." : "Aguardando contagem válida; valores ocultos."; return; }
        if (s.SpecialMarkers) { Status.Text = "Marcadores especiais encontrados: conferir unidades reveladas antes de calcular."; return; }
        if (PackageChoice.SelectedIndex < 0 || !int.TryParse(Package.Text, out int pkg) || !int.TryParse(Bonus.Text, out int bonus) || !int.TryParse(Courtesy.Text, out int courtesy) || !int.TryParse(Prior.Text, out int prior)
            || pkg < 0 || bonus < 0 || courtesy < 0 || prior < 0) { Status.Text = "Confira as quantidades."; return; }
        try {
            int quota = checked(pkg + bonus + courtesy + prior);
            QuotaLabel.Text = quota.ToString(); ExtraLabel.Text = Math.Max(0, s.Files - quota).ToString();
            QuotaHint.Text = s.Files < quota ? $"Ainda pode manter {quota - s.Files} fotos da cota." : "";
            if (!CommercialInput.TryMoney(Balance.Text, out long balance) || !CommercialInput.TryMoney(Unit.Text, out long unit) || unit <= 0) { Status.Text = "Informe saldo e preço da extra, em reais, sem ponto de milhar."; return; }
            var q = Pricing.Calculate(s.Files, pkg, bonus, courtesy, prior, balance, unit);
            AdditionalLabel.Text = "Novos adicionais: " + CommercialInput.Money(q.AdditionalCents);
            Result.Text = CommercialInput.Money(q.DueCents);
            if (!CommercialInput.TryMoney(Pix.Text, out long pix) || pix > q.DueCents) { Status.Text = "Valor em Pix/débito inválido."; return; }
            long card = q.DueCents - pix;
            bool hasMinimum = CommercialInput.TryMoney(Minimum.Text, out long min) && min > 0;
            var options = Pricing.Options(q.DueCents, card, min, hasMinimum && NormalCredit.IsChecked == true, hasMinimum && SpecialCredit.IsChecked == true);
            var lines = options.Select(n => CommercialInput.InstallmentLabel(card,n));
            InstallmentsLabel.Text = card == 0 ? (q.DueCents == 0 ? "Sem saldo a receber." : "Total em Pix/débito.") : "Cartão: " + CommercialInput.Money(card) + "\n" + string.Join("\n", lines);
            if (!hasMinimum && card > 0) InstallmentsLabel.Text += "\nInforme parcela mínima para simular 2x ou mais.";
            Status.Text = "Simulação local; valide os dados e condições no CRM. Cliques no painel podem retirar o foco do visualizador.";
        } catch (OverflowException) { ClearQuote(); Status.Text = "Valores acima do limite suportado."; }
    }
    private void FindWindows(object sender, RoutedEventArgs e) { ClosePreview(); ViewerList.ItemsSource = DwmPreview.FindPhotoWindows(); if (ViewerList.Items.Count == 1) ViewerList.SelectedIndex = 0; PreviewStatus.Text = ViewerList.Items.Count == 0 ? "Visualizador não identificado; abra as fotos primeiro." : "Confirme explicitamente a janela que deseja espelhar."; }
    private void StartPreview(object sender, RoutedEventArgs e)
    {
        ClosePreview();
        if (stale || ViewerList.SelectedItem is not PhotoWindow source) { PreviewStatus.Text = "Inicie a seleção e escolha a janela autorizada."; return; }
        if (!DwmPreview.TryCreate(this, source, out preview) || preview is null || !preview.Update(this, PreviewArea)) { ClosePreview(); PreviewStatus.Text = "DWM incompatível ou janela indisponível."; return; }
        PreviewPlaceholder.Visibility = Visibility.Collapsed;
        PreviewStatus.Text = "DWM experimental • retorne o foco ao visualizador • sem controle remoto";
    }
    private void StopPreview(object sender, RoutedEventArgs e) => ClosePreview();
    private void ClosePreview() { preview?.Dispose(); preview = null; PreviewPlaceholder.Visibility = Visibility.Visible; PreviewStatus.Text = "Desligada • não controla o visualizador"; }
}