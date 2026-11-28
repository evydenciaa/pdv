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
Console.WriteLine("Smoke assertions passed.");
