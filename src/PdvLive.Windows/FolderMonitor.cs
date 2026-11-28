using System.IO;
namespace PdvLive.Windows;
public sealed record FolderReading(FolderCount? Count, DateTimeOffset ObservedAt, bool Valid, bool WatcherActive);
/// One worker per session; watcher is a hint, enumeration is the authority.
public sealed class FolderMonitor : IDisposable
{
    private readonly CancellationTokenSource stop = new();
    private readonly SemaphoreSlim dirty = new(0, 1);
    private FolderReading reading = new(null, DateTimeOffset.MinValue, false, false);
    private int watcherFault;
    private int disposed;
    public FolderReading Reading => Volatile.Read(ref reading);
    public Task Completion { get; }
    public FolderMonitor(string path) { Completion = Task.Run(() => Run(path, stop.Token)); }
    public void RequestRescan() => Signal();
    private void Signal() { try { dirty.Release(); } catch (SemaphoreFullException) { } }
    private void OnError(object sender, ErrorEventArgs e) { Interlocked.Exchange(ref watcherFault, 1); Signal(); }
    private void OnChanged(object sender, FileSystemEventArgs e) => Signal();
    private void OnRenamed(object sender, RenamedEventArgs e) => Signal();
    private async Task Run(string path, CancellationToken token)
    {
        FileSystemWatcher? watcher = null;
        try {
            while (!token.IsCancellationRequested) {
                if (watcher is null || Interlocked.Exchange(ref watcherFault, 0) != 0) {
                    watcher?.Dispose(); watcher = null;
                    try {
                        watcher = new FileSystemWatcher(path) { IncludeSubdirectories = false, NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName };
                        watcher.Created += OnChanged; watcher.Deleted += OnChanged; watcher.Renamed += OnRenamed; watcher.Error += OnError;
                        watcher.EnableRaisingEvents = true;
                    } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException) { watcher?.Dispose(); watcher = null; }
                }
                try {
                    var started = DateTimeOffset.UtcNow;
                    var count = FolderScanner.Scan(path, token);
                    Volatile.Write(ref reading, new(count, started, true, watcher is not null));
                } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or OverflowException) {
                    Volatile.Write(ref reading, new(Reading.Count, Reading.ObservedAt, false, false));
                    watcher?.Dispose(); watcher = null;
                }
                if (await dirty.WaitAsync(TimeSpan.FromSeconds(3), token)) {
                    await Task.Delay(120, token);
                    dirty.Wait(0);
                }
            }
        } catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        finally { watcher?.Dispose(); }
    }
    public void Dispose()
    {
        if (Interlocked.Exchange(ref disposed, 1) == 0) stop.Cancel();
        // The worker may be blocked in OS I/O. No synchronous wait on the UI thread.
        // Callbacks may still be unwinding, so the small signaling objects are collected with this monitor.
    }
}