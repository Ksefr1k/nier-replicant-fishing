using System;
using System.IO;
using System.Drawing;
using System.Runtime.InteropServices;

partial class Fishing
{
    const string X = "libX11.so.6", Test = "libXtst.so.6";
    static IntPtr display;
    [DllImport(X)] static extern IntPtr XOpenDisplay(IntPtr name);
    [DllImport(X)] static extern int XGetInputFocus(IntPtr d, out IntPtr w, out int revert);
    [DllImport(X)] static extern int XGetClassHint(IntPtr d, IntPtr w, out ClassHint hint);
    [DllImport(X)] static extern int XFree(IntPtr p);
    [DllImport(X)] static extern int XQueryKeymap(IntPtr d, [Out] byte[] keys);
    [DllImport(X)] static extern byte XKeysymToKeycode(IntPtr d, UIntPtr sym);
    [DllImport(X)] static extern int XSync(IntPtr d, int discard);
    [DllImport(X)] static extern int XGetGeometry(IntPtr d, IntPtr w, out IntPtr root,
        out int x, out int y, out int width, out int height, out int border, out int depth);
    [DllImport(X)] static extern int XTranslateCoordinates(IntPtr d, IntPtr w, IntPtr root,
        int x, int y, out int rx, out int ry, out IntPtr child);
    [DllImport(Test)] static extern int XTestQueryExtension(IntPtr d, out int ev, out int err, out int major, out int minor);
    [DllImport(Test)] static extern int XTestFakeKeyEvent(IntPtr d, uint code, int press, UIntPtr delay);

    [StructLayout(LayoutKind.Sequential)]
    struct ClassHint { public IntPtr name, type; }
    static readonly byte[] keys = new byte[32], codes = new byte[256];

    static string LinuxPrefs()
    {
        string config = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
        if (String.IsNullOrEmpty(config) || !Path.IsPathRooted(config))
            config = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), ".config");
        string dir = Path.Combine(config, "nier-fishing");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, "Fishing-v6.ini");
    }

    static bool OpenDesktop()
    {
        int a,b,c,d;
        if (Environment.GetEnvironmentVariable("XDG_SESSION_TYPE") == "wayland" ||
            (display = XOpenDisplay(IntPtr.Zero)) == IntPtr.Zero ||
            XTestQueryExtension(display, out a, out b, out c, out d) == 0)
        {
            Console.Error.WriteLine("Нужен сеанс X11 с XTEST / X11 desktop with XTEST required");
            Environment.ExitCode = 1;
            return false;
        }
        // X keysyms for Return, Escape, Up, Down, F7-F9 and Latin controls.
        int[] vk = {13,27,38,40,118,119,120,32,65,68,69,70,83,87};
        uint[] sym = {0xff0d,0xff1b,0xff52,0xff54,0xffc4,0xffc5,0xffc6,32,97,100,101,102,115,119};
        for (int i=0; i<vk.Length; i++)
        {
            codes[vk[i]] = XKeysymToKeycode(display, (UIntPtr)sym[i]);
            if (codes[vk[i]] == 0)
            {
                Console.Error.WriteLine("Добавьте английскую раскладку / Enable an English keyboard layout");
                Environment.ExitCode = 1;
                return false;
            }
        }
        return true;
    }

    static IntPtr GetForegroundWindow()
    {
        IntPtr w;
        int revert;
        XGetInputFocus(display, out w, out revert);
        return w;
    }

    static bool IsGame(IntPtr w)
    {
        ClassHint hint;
        if (w.ToInt64() <= 1 || XGetClassHint(display,w,out hint) == 0) return false;
        try
        {
            foreach (IntPtr ptr in new[]{hint.name,hint.type})
            {
                string id = (Marshal.PtrToStringAnsi(ptr) ?? "").ToLowerInvariant();
                if (id == "steam_app_1113560" ||
                    (id.StartsWith("nier") && id.Contains("replicant") && id.EndsWith(".exe")))
                    return true;
            }
            return false;
        }
        finally
        {
            if (hint.name != IntPtr.Zero) XFree(hint.name);
            if (hint.type != IntPtr.Zero) XFree(hint.type);
        }
    }

    static bool GetClientRect(IntPtr w, out Rectangle r)
    {
        int x,y,width,height,border,depth;
        IntPtr root;
        r = Rectangle.Empty;
        if (XGetGeometry(display,w,out root,out x,out y,out width,out height,out border,out depth)==0) return false;
        r = new Rectangle(0,0,width,height);
        return true;
    }

    [DllImport(X)] static extern IntPtr XDefaultRootWindow(IntPtr d);
    static bool ClientToScreen(IntPtr w, ref Point p)
    {
        int x,y;
        IntPtr child;
        if (XTranslateCoordinates(display,w,XDefaultRootWindow(display),0,0,out x,out y,out child)==0)
            return false;
        p = new Point(x,y);
        return true;
    }

    static bool Down(int key)
    {
        XQueryKeymap(display,keys);
        byte code = codes[key];
        return code != 0 && (keys[code/8] & (1 << (code%8))) != 0;
    }

    void Send(int k, bool release)
    {
        if (!release && (game == IntPtr.Zero || game != GetForegroundWindow()))
            throw new OperationCanceledException();
        if (codes[k] == 0 || XTestFakeKeyEvent(display,codes[k],release ? 0 : 1,UIntPtr.Zero)==0)
            throw new Exception("Ошибка ввода X11 / X11 input error");
        XSync(display,0);
    }
}
