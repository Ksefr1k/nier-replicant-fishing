using System;
using System.Drawing;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Threading;
using System.IO;

partial class Fishing
{
#if !LINUX
    [DllImport("user32.dll")]
    static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]
    static extern uint GetWindowThreadProcessId(IntPtr h, out int pid);
    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")]
    static extern bool ClientToScreen(IntPtr h, ref Point p);
    [DllImport("user32.dll")]
    static extern bool GetClientRect(IntPtr h, out Rectangle r);
    [DllImport("user32.dll")]
    static extern uint MapVirtualKey(uint key, uint mode);
    [StructLayout(LayoutKind.Sequential)]
    struct KB
    {
        public ushort vk, scan;
        public uint flags, time;
        public IntPtr info;
    }

    [StructLayout(LayoutKind.Explicit)]
    struct Data
    {
        [FieldOffset(0)]
        public KB kb;
        [FieldOffset(0)]
        public Mouse m;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Mouse
    {
        public int x, y;
        public uint data, flags, time;
        public IntPtr info;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Input
    {
        public uint type;
        public Data data;
    }

    [DllImport("user32.dll", SetLastError = true)]
    static extern uint SendInput(uint count, Input[] inputs, int size);
    static bool Down(int key)
    {
        return GetAsyncKeyState(key) < 0;
    }
#endif

    bool Quit()
    {
        return game != GetForegroundWindow() || Down(120) || Down(27) || (!prev8 && Down(119));
    }

#if !LINUX
    void Send(int k, bool release)
    {
        var i = new Input
        {
            type = 1
        };
        i.data.kb.scan = (ushort)MapVirtualKey((uint)k, 0);
        i.data.kb.flags = 8u | (release ? 2u : 0u) | ((k == 38 || k == 40) ? 1u : 0u);
        if (SendInput(1, new[] { i }, Marshal.SizeOf(typeof(Input))) != 1)
            throw new Exception("Windows не приняла нажатие");
    }
#endif

    void Hold(int k, int duration, int second = 0)
    {
        if (Quit())
            throw new OperationCanceledException();
        if (Down(k) || (second > 0 && Down(second)))
            throw new Exception("Отпусти игровые клавиши и нажми F8");
        Send(k, false);
        try
        {
            if (second != 0)
                Send(second, false);
            try
            {
                long end = clock.ElapsedMilliseconds + duration;
                while (clock.ElapsedMilliseconds < end)
                {
                    if (Quit())
                    {
                        prev8 = Down(119);
                        throw new OperationCanceledException();
                    }

                    Thread.Sleep(5);
                }
            }
            finally
            {
                if (second != 0)
                    Send(second, true);
            }
        }
        finally
        {
            Send(k, true);
        }
    }

    int lateral;
    bool back;
    void ReleaseReel()
    {
        try
        {
            if (lateral != 0)
            {
                Send(lateral, true);
                lateral = 0;
            }
        }
        finally
        {
            if (back)
            {
                Send(83, true);
                back = false;
            }
        }
    }

    void SetReel()
    {
        if (run.phase != Phase.Fight)
        {
            ReleaseReel();
            return;
        }

        if (Quit())
            throw new OperationCanceledException();
        int wanted = run.side < 0 ? 65 : run.side > 0 ? 68 : 0;
        if (lateral != wanted && lateral != 0)
        {
            Send(lateral, true);
            lateral = 0;
        }

        if (!back)
        {
            if (Down(83) || Down(65) || Down(68))
                throw new Exception("Отпусти S, A и D");
            Send(83, false);
            back = true;
        }

        if (wanted != 0 && lateral == 0)
        {
            if (Quit())
                throw new OperationCanceledException();
            if (Down(wanted))
                throw new Exception("Отпусти A и D");
            Send(wanted, false);
            lateral = wanted;
        }
    }

    void SafeRelease()
    {
        try
        {
            ReleaseReel();
        }
        catch (Exception)
        {
            run.Stop("Отпусти S, A и D на клавиатуре");
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        timer.Stop();
        SafeRelease();
        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            timer.Dispose();
            SafeRelease();
            screen.Dispose();
            if (appIcon != null) appIcon.Dispose();
            if (scaled != null)
                scaled.Dispose();
        }

        base.Dispose(disposing);
    }

    Bitmap scaled;
    public static void Normalize(Graphics g, Bitmap from)
    {
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Bilinear;
        g.DrawImage(from, new Rectangle(0, 0, 1920, 1080), 0, 0, from.Width, from.Height, GraphicsUnit.Pixel);
    }

    void ActOn(Act action)
    {
        int cast = new[]
        {
            70,
            13,
            32,
            69
        }[choice[3]];
        switch (action)
        {
            case Act.Forward:
                Hold(87, 90);
                break;
            case Act.Fish:
                Hold(cast, 47);
                break;
            case Act.Down:
                Hold(40, 34);
                break;
            case Act.Up:
                Hold(38, 34);
                break;
            case Act.Accept:
                Hold(13, 44);
                break;
            case Act.Dismiss:
                // Respect custom bindings first. Once the same panel persists,
                // alternate Enter and F only while it is still visible.
                int dismiss = new[] { 13, 70, 32 }[choice[4]];
                if (run.dismissAttempt >= 4 && run.dismissAttempt % 2 == 0)
                    dismiss = dismiss == 13 ? 70 : 13;
                Hold(dismiss, 120);
                break;
            case Act.Strike:
                int k = new[]
                {
                    83,
                    70,
                    70,
                    13,
                    32,
                    69
                }[choice[2]];
                Hold(k, new[] { 180, 90, 300, 450 }[choice[5]], choice[2] == 2 ? 83 : 0);
                run.Log(run.lastReason + "  /  " + new[] { "S", "F", "F + S", "Enter", "Space", "E" }[choice[2]] + "  /  " + run.lastStrike);
                break;
        }
    }

    void Start(long t)
    {
        countdown = 0;
        game = GetForegroundWindow();
#if LINUX
        if (!IsGame(game))
        {
            run.Stop("Перейди в NieR Replicant и нажми F8");
            return;
        }
#else
        int pid;
        GetWindowThreadProcessId(game, out pid);
        using (Process p = Process.GetProcessById(pid))
        {
            string id = p.ProcessName.ToLowerInvariant();
            if (!id.StartsWith("nier") || !id.Contains("replicant"))
            {
                run.Stop("Перейди в NieR Replicant и нажми F8");
                return;
            }
        }
#endif

        run.autoReel = choice[6] != 1;
        run.returnToShore = choice[6] == 0;
        run.target = choice[0] + 1;
        run.style = choice[1];
        run.Begin(t);
    }

    void Tick(object sender, EventArgs e)
    {
        try
        {
            long t = clock.ElapsedMilliseconds;
            bool k8 = Down(119), press = k8 && !prev8;
            prev8 = k8;
            bool k7 = Down(118), manual = k7 && !prev7;
            prev7 = k7;
            if (Down(120) || Down(27))
            {
                countdown = 0;
                if (run.Active)
                    run.Stop("Остановлено");
                return;
            }

            if (!run.Active)
            {
                if (press || (countdown > 0 && t >= countdown))
                    Start(t);
                return;
            }

            if (press || game != GetForegroundWindow())
            {
                run.Stop("Остановлено");
                return;
            }

            if (t < run.next)
                return;
            Rectangle r;
            Point pos = Point.Empty;
            if (!GetClientRect(game, out r) || !ClientToScreen(game, ref pos) || r.Width < 1260 || r.Height < 700 || r.Width > 4096 || Math.Abs((double)r.Width / r.Height - 16.0 / 9) > 0.025)
            {
                run.Stop("Нужен формат 16:9, от 720p до 4K");
                return;
            }

            using (Graphics g = Graphics.FromImage(screen))
            {
                // Capture the active part of the screen only. The HUD, rod and menu stay in this area.
                if (Math.Abs(r.Width - 1920) < 8 && Math.Abs(r.Height - 1080) < 9)
                {
                    g.CopyFromScreen(pos.X + 112, pos.Y + 96, 112, 96, new Size(1704, 956));
                }
                else
                {
                    if (scaled == null || scaled.Size != r.Size)
                    {
                        if (scaled != null)
                            scaled.Dispose();
                        scaled = new Bitmap(r.Width, r.Height);
                    }

                    using (Graphics capture = Graphics.FromImage(scaled))
                        capture.CopyFromScreen(pos, Point.Empty, r.Size);
                    Normalize(g, scaled);
                }
            }

            Act a = run.Step(screen, t, manual);
            SetReel();
            ActOn(a);
        }
        catch (OperationCanceledException)
        {
            run.Stop("Остановлено");
        }
        catch (Exception ex)
        {
            run.Stop(ex.Message);
        }
        finally
        {
            if (!run.Active)
                SafeRelease();
            timer.Interval = run.Active ? 15 : 45;
            long now = clock.ElapsedMilliseconds;
            if (now >= nextPaint || !run.Active && nextPaint - now > 250)
            {
                nextPaint = now + (run.Active || countdown > 0 ? 160 : 450);
                Invalidate();
            }
        }
    }

    [STAThread]
    static void Main()
    {
#if LINUX
        if (!OpenDesktop()) return;
#else
        SetProcessDPIAware();
#endif
        Application.EnableVisualStyles();
        using (Mutex mutex = new Mutex(true, "Local\\NieRFishing5", out single))
        {
            if (!single)
            {
                MessageBox.Show("Рыбалка уже запущена / Fishing is already running");
                return;
            }

            using (Fishing f = new Fishing())
                Application.Run(f);
        }
    }

    static bool single;
}


