using PdvLive.Core;
using PdvLive.Windows;
static void Assert(bool condition) { if (!condition) throw new Exception("Smoke assertion failed"); }
Assert(Pricing.Calculate(35,20,0,0,10,58000,2200) == new Quote(30,5,11000,69000));
Assert(Pricing.Calculate(5,4,0,1,0,9800,2200).Extras == 0);
Assert(Pricing.Calculate(25,4,0,0,21,0,2200).DueCents == 0);
Assert(Pricing.Split(35000,3).SequenceEqual(new long[]{11666,11667,11667}));
Assert(Pricing.Options(100000,100000,0,true,true).SequenceEqual(new[]{1,2,3}));
Assert(Pricing.Options(100001,100001,0,true,true).SequenceEqual(new[]{1,2,3,6}));
Assert(Pricing.Options(100001,100001,20000,true,true).SequenceEqual(new[]{1,2,3}));
var path = Path.Combine(Path.GetTempPath(), "pdv-smoke-"+Guid.NewGuid());
Directory.CreateDirectory(path);
try {
    File.WriteAllText(Path.Combine(path,"a.JPG"),"synthetic");
    File.WriteAllText(Path.Combine(path,"b.txt"),"synthetic");
    Assert(FolderScanner.Scan(path).Files == 1);
    File.WriteAllText(Path.Combine(path,"2x c.jpeg"),"synthetic");
    Assert(FolderScanner.Scan(path) == new FolderCount(2,true));
    File.Delete(Path.Combine(path,"a.JPG"));
    Assert(FolderScanner.Scan(path).Files == 1);
} finally { Directory.Delete(path,true); }
Assert(CommercialInput.TryMoney("22,00", out long money) && money == 2200);
Assert(CommercialInput.TryMoney("0", out money) && money == 0);
Assert(!CommercialInput.TryMoney("22.00", out _));
Assert(!CommercialInput.TryMoney("0,001", out _));
Assert(!CommercialInput.TryMoney("-1", out _));
Assert(!CommercialInput.TryMoney("", out _));
Assert(Pricing.Options(100001,0,100,true,true).Length == 0);
Assert(Pricing.Options(100001,50000,20000,true,true).SequenceEqual(new[]{1,2}));
Assert(Pricing.Calculate(35,35,0,0,0,0,2200).DueCents == 0);
Assert(Pricing.Calculate(4,4,1,0,0,9800,2200).Extras == 0);
Assert(Pricing.Calculate(42,20,3,1,5,36000,2200) == new Quote(29,13,28600,64600));
for (int count = 1; count <= 12; count++) {
    long[] split = Pricing.Split(100001,count);
    Assert(split.Sum() == 100001 && split.Max()-split.Min() <= 1);
}
static async Task Until(Func<bool> condition, string label)
{
    var deadline = DateTime.UtcNow.AddSeconds(15);
    while (!condition()) {
        if (DateTime.UtcNow >= deadline) throw new Exception("Timeout: " + label);
        await Task.Delay(50);
    }
}
string monitored = Path.Combine(Path.GetTempPath(), "pdv-monitor-"+Guid.NewGuid());
Directory.CreateDirectory(monitored);
var watcher = new FolderMonitor(monitored);
try {
    await Until(() => watcher.Reading.Valid && watcher.Reading.Count?.Files == 0, "initial");
    for (int i=0; i<100; i++) File.WriteAllText(Path.Combine(monitored,$"{i}.jpg"),"fixture");
    await Until(() => watcher.Reading.Valid && watcher.Reading.Count?.Files == 100, "burst");
    File.Delete(Path.Combine(monitored,"0.jpg"));
    await Until(() => watcher.Reading.Valid && watcher.Reading.Count?.Files == 99, "delete");
    File.WriteAllText(Path.Combine(monitored,"0.jpg"),"fixture");
    await Until(() => watcher.Reading.Valid && watcher.Reading.Count?.Files == 100, "restore");
    File.Move(Path.Combine(monitored,"1.jpg"),Path.Combine(monitored," 2x 1.jpg"));
    await Until(() => watcher.Reading.Valid && watcher.Reading.Count?.SpecialMarkers == true, "marker rename");
    Directory.Delete(monitored,true);
    watcher.RequestRescan();
    await Until(() => !watcher.Reading.Valid, "disconnected");
    Assert(watcher.Reading.Count?.Files == 100);
    Directory.CreateDirectory(monitored);
    await Until(() => watcher.Reading.Valid && watcher.Reading.Count?.Files == 0, "reconnected");
} finally {
    watcher.Dispose();
    await watcher.Completion.WaitAsync(TimeSpan.FromSeconds(15));
    if (Directory.Exists(monitored)) Directory.Delete(monitored,true);
}
Console.WriteLine("Smoke assertions passed.");
