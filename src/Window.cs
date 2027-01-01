using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Collections.Generic;

partial class Fishing : Form
{
    readonly Icon appIcon;
    readonly Session run = new Session();
    readonly Stopwatch clock = Stopwatch.StartNew();
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    readonly Bitmap screen = new Bitmap(1920, 1080, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
    readonly int[] choice =
    {
        2,
        3,
        0,
        0,
        0,
        0,
        0
    };
    readonly string[][] lists =
    {
        new[]
        {
            "1   Пескожил",
            "2   Земляной червь",
            "3   Приманка",
            "4   Строка 4",
            "5   Строка 5",
            "6   Строка 6",
            "7   Строка 7"
        },
        new[]
        {
            "Первый рывок",
            "Сильная поклёвка",
            "Только погружение",
            "Авто · по месту и наживке"
        },
        new[]
        {
            "S   ·   потянуть назад",
            "F   ·   действие",
            "F + S   ·   вместе",
            "Enter",
            "Пробел",
            "E"
        },
        new[]
        {
            "F",
            "Enter",
            "Пробел",
            "E"
        },
        new[]
        {
            "Enter",
            "F",
            "Пробел"
        },
        new[]
        {
            "180 мс",
            "90 мс",
            "300 мс",
            "450 мс"
        },
        new[]
        {
            "Вываживание + возврат к воде",
            "Только подсечка",
            "Автовываживание · S / A / D"
        }
    };
    readonly Rectangle[] fields =
    {
        new Rectangle(42, 271, 300, 42),
        new Rectangle(42, 351, 300, 42),
        new Rectangle(42, 271, 300, 42),
        new Rectangle(42, 351, 140, 42),
        new Rectangle(200, 351, 142, 42),
        new Rectangle(42, 450, 300, 42),
        new Rectangle(42, 450, 300, 42)
    };
    readonly Rectangle minus = new Rectangle(402, 271, 43, 42), plus = new Rectangle(661, 271, 43, 42), startBtn = new Rectangle(402, 523, 302, 47);
    int hot = -1;
    long countdown, nextPaint;
    IntPtr game;
    bool prev8, prev7;
#if LINUX
    readonly string prefs = LinuxPrefs();
#else
    readonly string prefs = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fishing-v6.ini");
#endif
    Fishing()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        AutoScaleMode = AutoScaleMode.None;
#if LINUX
        string iconFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fishing.ico");
        if (File.Exists(iconFile)) appIcon = new Icon(iconFile, 32, 32);
#else
        appIcon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
#endif
        if (appIcon != null) Icon = appIcon;
        Text = "Рыбалка   /   NieR Replicant    •    6.0 beta 4";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(746, 662);
        BackColor = Col(0x0C131D);
        try
        {
            string[] lines = File.ReadAllLines(prefs);
            for (int i = 0; i < choice.Length; i++)
            {
                int v = int.Parse(lines[i]);
                if (v >= 0 && v < lists[i].Length)
                    choice[i] = v;
            }

            // Upgrade the old default lure preset. Preserve later explicit overrides.
            if (lines.Length < 10 && choice[0] == 2 && choice[1] == 1) choice[1] = 3;
            run.limit = Math.Max(1, Math.Min(999, int.Parse(lines[7])));
            if (lines.Length > 8)
                english = lines[8] == "en";
        }
        catch
        {
        }

        Text = Translate(Text);
        timer.Interval = 35;
        timer.Tick += Tick;
        timer.Start();
    }

    void Store()
    {
        try
        {
            var lines = new List<string>();
            foreach (int i in choice)
                lines.Add(i.ToString());
            lines.Add(run.limit.ToString());
            lines.Add(english ? "en" : "ru");
            lines.Add("beta4");
            File.WriteAllLines(prefs, lines.ToArray());
        }
        catch
        {
        }

        Invalidate();
    }

    static Color Col(int rgb)
    {
        return Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);
    }

    static void Round(Graphics g, int x, int y, int w, int h, int r, int fill)
    {
        using (GraphicsPath p = new GraphicsPath())
        using (SolidBrush b = new SolidBrush(Col(fill)))
        {
            int a = r * 2;
            p.AddArc(x, y, a, a, 180, 90);
            p.AddArc(x + w - a, y, a, a, 270, 90);
            p.AddArc(x + w - a, y + h - a, a, a, 0, 90);
            p.AddArc(x, y + h - a, a, a, 90, 90);
            p.CloseFigure();
            g.FillPath(b, p);
        }
    }

    void Txt(Graphics g, string s, int x, int y, int w, int h, int size, int color, bool bold = false, bool center = false)
    {
        using (Font f = new Font(bold ? "Segoe UI Semibold" : "Segoe UI", size, GraphicsUnit.Pixel))
        using (SolidBrush b = new SolidBrush(Col(color)))
        using (StringFormat fmt = new StringFormat())
        {
            fmt.FormatFlags = StringFormatFlags.NoWrap;
            fmt.Trimming = StringTrimming.EllipsisCharacter;
            fmt.LineAlignment = StringAlignment.Center;
            if (center)
                fmt.Alignment = StringAlignment.Center;
            g.DrawString(Translate(s ?? ""), f, b, new RectangleF(x, y, w, h), fmt);
        }
    }

    static void Line(Graphics g, int c, float k, int x, int y, int a, int b)
    {
        using (Pen p = new Pen(Col(c), k))
            g.DrawLine(p, x, y, a, b);
    }

    void Banner(Graphics g)
    {
        using (var b = new LinearGradientBrush(new Point(0, 0), new Point(746, 150), Col(0x102337), Col(0x234859)))
            g.FillRectangle(b, 0, 0, 746, 135);
        using (var b = new SolidBrush(Col(0xFFCE8D)))
            g.FillEllipse(b, 553, 22, 82, 82);
        using (var b = new SolidBrush(Col(0x315665)))
            g.FillPolygon(b, new[] { new Point(305, 112), new Point(425, 69), new Point(463, 77), new Point(538, 54), new Point(608, 84), new Point(691, 43), new Point(746, 58), new Point(746, 135), new Point(305, 135) });
        using (var b = new SolidBrush(Col(0x1B3D4C)))
            g.FillPolygon(b, new[] { new Point(340, 113), new Point(450, 86), new Point(508, 93), new Point(653, 66), new Point(746, 86), new Point(746, 135), new Point(340, 135) });
        using (var b = new SolidBrush(Col(0x102B39)))
            g.FillPolygon(b, new[] { new Point(260, 135), new Point(381, 104), new Point(450, 101), new Point(746, 101), new Point(746, 135) });
        for (int i = 0; i < 12; i++)
        {
            int x = 561 + i * 31 % 49;
            Line(g, 0xC4AC7B, 1, x, 103 + i * 2, x + 34 - i * 2, 103 + i * 2);
        }

        using (Pen p = new Pen(Col(0xD6F0EB), 1.3f))
        {
            g.DrawBezier(p, 746, 12, 710, 10, 678, 15, 667, 39);
            g.DrawLine(p, 667, 39, 667, 105);
            g.DrawEllipse(p, 643, 110, 48, 6);
            g.DrawArc(p, 626, 107, 82, 14, 10, 159);
        }

        using (var b = new SolidBrush(Col(0xFF916A)))
            g.FillEllipse(b, 662, 100, 10, 13);
        Txt(g, "NIER  REPLICANT     /     6.0 BETA 4", 31, 14, 310, 24, 12, 0x93CBC9, true);
        Txt(g, "Рыбалка", 28, 34, 350, 52, 37, fg, true);
        Txt(g, "Заброс, подсечка и вываживание", 31, 87, 366, 24, 15, 0xD6EAEC);
    }

    const int card = 0x172330, fg = 0xEDF5FC, muted = 0xACC1CE, mint = 0x66E2C7, field = 0x223447, hover = 0x304B60;
    bool advanced, english = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName != "ru";
#if !LINUX
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        int on = 1;
        DwmSetWindowAttribute(Handle, 20, ref on, 4);
    }
#endif
    readonly Rectangle language = new Rectangle(338, 19, 100, 34);
    readonly Rectangle page = new Rectangle(42, 523, 300, 47);
    bool VisibleField(int i)
    {
        return (i >= 2 && i <= 5) == advanced;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        Banner(g);
        Round(g, 338, 19, 100, 34, 11, 0x0D1D2B);
        Round(g, english ? 388 : 341, 22, 47, 28, 8, mint);
        Txt(g, "RU", 341, 22, 47, 28, 13, english ? muted : card, true, true);
        Txt(g, "EN", 388, 22, 47, 28, 13, english ? card : muted, true, true);
        Round(g, 22, 151, 702, 58, 14, card);
        bool live = run.Active;
        Round(g, 43, 175, 10, 10, 5, live ? mint : 0xE2A057);
        Txt(g, countdown > 0 ? (english ? "Switch to the game  ·  " : "Перейди в игру  ·  ") + Math.Max(1, (countdown - clock.ElapsedMilliseconds + 999) / 1000) + (english ? " s" : " с") : run.status, 64, 158, 477, 42, 16, fg, true);
        Txt(g, live ? "ЛОВЛЯ ИДЁТ" : "ОЖИДАНИЕ", 542, 163, 162, 34, 12, live ? mint : muted, true, true);
        Round(g, 22, 224, 340, 367, 16, card);
        Round(g, 382, 224, 342, 367, 16, card);
        Txt(g, advanced ? "Клавиша подсечки" : "Наживка по номеру строки", 41, 237, 300, 30, 14, muted, true);
        Txt(g, advanced ? "Заброс" : "Когда подсекать", 41, 318, 300, 30, 14, muted, true);
        if (advanced)
            Txt(g, "Закрытие", 200, 318, 142, 30, 14, muted, true);
        Txt(g, advanced ? "Удержание при подсечке" : "После подсечки", 41, 419, 300, 30, 14, muted, true);
        Txt(g, advanced ? "Зацепить рыбу в момент поклёвки" : new[] { "Для волосозуба (Sandfish) и марлина", "Для обычной рыбы", "Если изгиб удочки не виден", "На песке со строкой 3 — первый рывок" }[choice[1]], 42, advanced ? 494 : 393, 300, 22, 12, mint);
        for (int i = 0; i < fields.Length; i++)
        {
            if (!VisibleField(i))
                continue;
            Rectangle a = fields[i];
            Round(g, a.X, a.Y, a.Width, a.Height, 9, hot == i ? hover : field);
            Txt(g, lists[i][choice[i]], a.X + 9, a.Y, a.Width - 28, a.Height, 15, fg, true);
            int x = a.Right - 17, y = a.Y + 20;
            Line(g, muted, 1.6f, x - 4, y - 2, x, y + 2);
            Line(g, muted, 1.6f, x, y + 2, x + 4, y - 2);
        }

        Round(g, 42, 523, 300, 47, 10, hot == 11 ? hover : field);
        Txt(g, advanced ? "Вернуться к рыбалке" : "Настроить клавиши", 42, 523, 300, 47, 15, mint, true, true);
        Txt(g, "Лимит забросов", 401, 237, 300, 30, 14, muted, true);
        Round(g, 402, 271, 302, 42, 9, field);
        Txt(g, run.limit.ToString(), 453, 271, 198, 41, 20, fg, true, true);
        for (int i = 0; i < 2; i++)
        {
            int x = i == 0 ? 402 : 661;
            Round(g, x, 271, 43, 42, 9, hot == i + 7 ? hover : 0x204244);
            Txt(g, i == 0 ? "−" : "+", x, 269, 43, 43, 24, mint, true, true);
        }

        string[] nums =
        {
            run.casts.ToString(),
            run.attempts.ToString(),
            run.hits.ToString()
        };
        for (int i = 0; i < 3; i++)
        {
            int x = 400 + 103 * i;
            Txt(g, nums[i], x, 321, 98, 39, 26, i == 2 ? mint : fg, true);
            Txt(g, new[] { "Забросы", "Подсечки", "Уловы" }[i], x, 356, 100, 23, 13, muted);
        }

        Line(g, hover, 1, 402, 389, 704, 389);
        Txt(g, "Последние действия", 400, 395, 300, 28, 14, muted, true);
        for (int i = 0; i < 3; i++)
            Txt(g, run.history[i], 400, 423 + i * 28, 306, 26, 14, i == 0 ? fg : muted, i == 0);
        Round(g, 402, 523, 302, 47, 10, live ? 0xFF907D : hot == 9 ? 0x94F5DC : mint);
        Txt(g, live ? "Остановить" : countdown > 0 ? "Отменить запуск" : "Запустить через 4 секунды", 402, 522, 302, 48, 16, card, true, true);
        int[] xx =
        {
            31,
            278,
            512
        };
        for (int i = 0; i < 3; i++)
        {
            Round(g, xx[i], 610, 42, 30, 7, field);
            Txt(g, new[] { "F8", "F7", "F9" }[i], xx[i], 610, 42, 30, 14, fg, true, true);
            Txt(g, new[] { "Старт / стоп", "Подсечь вручную", "Остановить" }[i], xx[i] + 50, 608, 175, 34, 14, muted, true);
        }
    }

    int Hit(Point p)
    {
        if (startBtn.Contains(p))
            return 9;
        if (run.Active || countdown != 0)
            return -1;
        if (language.Contains(p))
            return 10;
        if (page.Contains(p))
            return 11;
        for (int i = 0; i < fields.Length; i++)
            if (VisibleField(i) && fields[i].Contains(p))
                return i;
        return minus.Contains(p) ? 7 : plus.Contains(p) ? 8 : -1;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        int i = Hit(e.Location);
        if (hot != i)
        {
            hot = i;
            Cursor = i < 0 ? Cursors.Default : Cursors.Hand;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        hot = -1;
        Invalidate();
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        if (!run.Active && countdown == 0 && new Rectangle(402, 271, 302, 42).Contains(e.Location))
        {
            run.limit = Math.Max(1, Math.Min(999, run.limit + Math.Sign(e.Delta)));
            Store();
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        int i = Hit(e.Location);
        if (e.Button != MouseButtons.Left || i < 0)
            return;
        if (i == 10)
        {
            english = e.X >= 388;
            Text = Translate("Рыбалка   /   NieR Replicant    •    6.0 beta 4");
            Store();
            return;
        }

        if (i == 11)
        {
            advanced = !advanced;
            Invalidate();
            return;
        }

        if (i == 9)
        {
            if (run.Active)
            {
                run.Stop("Остановлено");
                SafeRelease();
            }
            else
                countdown = countdown > 0 ? 0 : clock.ElapsedMilliseconds + 4000;
            Invalidate();
            return;
        }

        if (i == 7 || i == 8)
        {
            run.limit = Math.Max(1, Math.Min(999, run.limit + (i == 7 ? -1 : 1) * (ModifierKeys == Keys.Shift ? 10 : 1)));
            Store();
            return;
        }

        var pop = new ContextMenuStrip
        {
            ShowImageMargin = false,
            Font = new Font("Segoe UI", 11),
            BackColor = Col(field),
            ForeColor = Col(fg),
            Renderer = new DarkMenu()
        };
        for (int n = 0; n < lists[i].Length; n++)
        {
            int value = n;
            var item = pop.Items.Add((choice[i] == n ? "✓   " : "     ") + Translate(lists[i][n]));
            item.Click += delegate
            {
                choice[i] = value;
                Store();
            };
        }

        pop.Closed += delegate
        {
            BeginInvoke((Action)delegate
            {
                pop.Dispose();
            });
        };
        pop.Show(this, fields[i].Left, fields[i].Bottom);
    }

    class DarkMenu : ToolStripProfessionalRenderer
    {
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            using (var b = new SolidBrush(Col(e.Item.Selected ? hover : field)))
                e.Graphics.FillRectangle(b, new Rectangle(Point.Empty, e.Item.Size));
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            e.Graphics.Clear(Col(field));
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
        }
    }
}


