using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;
namespace PdvLive.App;
public sealed record PhotoWindow(IntPtr Handle, uint Pid, string Title);
/// Experimental, local-only compositor thumbnail. No pixel copies, no input forwarding.
internal sealed class DwmPreview : IDisposable
{
    private IntPtr thumbnail;
    private readonly PhotoWindow source;
    private DwmPreview(IntPtr handle, PhotoWindow source) { thumbnail = handle; this.source = source; }
    public static IReadOnlyList<PhotoWindow> FindPhotoWindows()
    {
        var list = new List<PhotoWindow>();
        EnumWindows((h, _) => {
            if (!IsWindowVisible(h) || IsIconic(h)) return true;
            GetWindowThreadProcessId(h, out uint pid);
            var title = new StringBuilder(512); GetWindowText(h,title,title.Capacity);
            string name = title.ToString();
            if (name.Length == 0 || pid == (uint)Environment.ProcessId) return true;
            try {
                using var p = Process.GetProcessById((int)pid);
                string process = p.ProcessName;
                bool photoTitle = name.Contains("Fotos", StringComparison.OrdinalIgnoreCase) || name.Contains("Photos", StringComparison.OrdinalIgnoreCase) || name.Contains("Photo Viewer", StringComparison.OrdinalIgnoreCase) || name.Contains("Visualizador de Fotos", StringComparison.OrdinalIgnoreCase);
                if (process.Equals("Microsoft.Photos", StringComparison.OrdinalIgnoreCase) || process.Equals("Photos", StringComparison.OrdinalIgnoreCase) || (photoTitle && (process.Equals("ApplicationFrameHost", StringComparison.OrdinalIgnoreCase) || process.Equals("dllhost", StringComparison.OrdinalIgnoreCase) || process.Equals("rundll32", StringComparison.OrdinalIgnoreCase))))
                    list.Add(new(h,pid,name));
            } catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception) { }
            return true;
        }, IntPtr.Zero);
        return list;
    }
    private static bool Valid(PhotoWindow w) { GetWindowThreadProcessId(w.Handle, out uint pid); return pid == w.Pid && IsWindowVisible(w.Handle) && !IsIconic(w.Handle); }
    public static bool TryCreate(Window owner, PhotoWindow source, out DwmPreview? result)
    {
        result = null;
        if (!Valid(source)) return false;
        int hr = DwmRegisterThumbnail(new WindowInteropHelper(owner).Handle, source.Handle, out IntPtr handle);
        if (hr < 0 || handle == IntPtr.Zero) return false;
        result = new(handle,source); return true;
    }
    public bool Update(Window owner, FrameworkElement area)
    {
        if (thumbnail == IntPtr.Zero || !Valid(source) || owner.WindowState == WindowState.Minimized || area.ActualWidth <= 0 || area.ActualHeight <= 0) return false;
        if (DwmQueryThumbnailSourceSize(thumbnail,out SizeNative size) < 0 || size.Width <= 0 || size.Height <= 0) return false;
        var origin = new PointNative { X=0, Y=0 };
        if (!ClientToScreen(new WindowInteropHelper(owner).Handle,ref origin)) return false;
        Point a = area.PointToScreen(new Point(0,0)), b = area.PointToScreen(new Point(area.ActualWidth,area.ActualHeight));
        double scale = Math.Min((b.X-a.X)/size.Width,(b.Y-a.Y)/size.Height);
        if (scale <= 0) return false;
        int width = Math.Max(1,(int)(size.Width*scale)), height = Math.Max(1,(int)(size.Height*scale));
        int x = (int)(a.X-origin.X+(b.X-a.X-width)/2), y = (int)(a.Y-origin.Y+(b.Y-a.Y-height)/2);
        var props = new ThumbnailProperties { Flags=1|4|8, Destination=new RectNative { Left=x,Top=y,Right=x+width,Bottom=y+height }, Source=default, Opacity=255, Visible=true, SourceClientAreaOnly=false };
        return DwmUpdateThumbnailProperties(thumbnail,ref props) >= 0;
    }
    public void Dispose() { if(thumbnail != IntPtr.Zero) { DwmUnregisterThumbnail(thumbnail); thumbnail=IntPtr.Zero; } }
    private delegate bool EnumCallback(IntPtr hwnd, IntPtr param);
    [DllImport("user32.dll")] private static extern bool EnumWindows(EnumCallback cb,IntPtr param);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] private static extern int GetWindowText(IntPtr hwnd,StringBuilder text,int max);
    [DllImport("user32.dll")] private static extern bool ClientToScreen(IntPtr hwnd,ref PointNative p);
    [DllImport("dwmapi.dll")] private static extern int DwmRegisterThumbnail(IntPtr dest,IntPtr src,out IntPtr thumbnail);
    [DllImport("dwmapi.dll")] private static extern int DwmQueryThumbnailSourceSize(IntPtr thumbnail,out SizeNative size);
    [DllImport("dwmapi.dll")] private static extern int DwmUpdateThumbnailProperties(IntPtr thumbnail,ref ThumbnailProperties properties);
    [DllImport("dwmapi.dll")] private static extern int DwmUnregisterThumbnail(IntPtr thumbnail);
    [StructLayout(LayoutKind.Sequential)] private struct PointNative { public int X,Y; }
    [StructLayout(LayoutKind.Sequential)] private struct SizeNative { public int Width,Height; public SizeNative() { Width=0; Height=0; } }
    [StructLayout(LayoutKind.Sequential)] private struct RectNative { public int Left,Top,Right,Bottom; }
    [StructLayout(LayoutKind.Sequential)] private struct ThumbnailProperties { public uint Flags; public RectNative Destination, Source; public byte Opacity; [MarshalAs(UnmanagedType.Bool)] public bool Visible; [MarshalAs(UnmanagedType.Bool)] public bool SourceClientAreaOnly; }
}