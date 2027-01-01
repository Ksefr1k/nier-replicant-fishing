using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

class Checks
{
    static int checks;
    static void Check(bool success, string label)
    {
        if (!success)
            throw new Exception("Test failed: " + label);
        checks++;
    }

    static Bitmap Scene(int length, int x)
    {
        var b = new Bitmap(1920, 1080, PixelFormat.Format32bppRgb);
        using (Graphics g = Graphics.FromImage(b))
        {
            g.Clear(Color.FromArgb(78, 98, 118));
            g.FillRectangle(Brushes.Black, 580, 1005, 736, 20);
            g.FillRectangle(Brushes.DimGray, 588, 1009, 718, 14);
            using (var blue = new SolidBrush(Color.FromArgb(62, 78, 162)))
                g.FillRectangle(blue, 588, 1009, length, 14);
            if (x != 0)
                g.FillEllipse(Brushes.White, x - 48, 211, 96, 59);
        }

        return b;
    }

    static Session Hook(Bitmap b, bool auto)
    {
        Session s = new Session
        {
            autoReel = auto
        };
        s.Begin(0);
        s.phase = Phase.Track;
        s.tracker = new Tracker();
        s.casts = 1;
        Check(s.Step(b, 200, true) == Act.Strike, "manual strike");
        return s;
    }

    [STAThread]
    static void Main()
    {
        using (Bitmap blank = new Bitmap(1920, 1080))
        using (Bitmap left = Scene(456, 520))
        using (Bitmap right = Scene(324, 1450))
        using (Bitmap middle = Scene(200, 960))
        {
            Check(FightVision.Gauge(blank) == -1, "empty");
            Check(FightVision.Gauge(left) >= 450, "bar");
            Check(Math.Abs(FightVision.Splash(left) - 520) < 70, "splash");
            Check(Math.Abs(FightVision.Splash(right) - 1450) < 70, "right splash");
            foreach (int width in new[]
            {
                1280,
                1600,
                1920,
                2560,
                3840
            }

            )
            {
                using (Bitmap scaled = new Bitmap(left, width, width * 9 / 16))
                using (Bitmap b = new Bitmap(1920, 1080))
                using (Graphics g = Graphics.FromImage(b))
                {
                    Fishing.Normalize(g, scaled);
                    Check(Math.Abs(FightVision.Gauge(b) - 456) < 15, "scaled bar " + width);
                }
            }

            var s = Hook(blank, true);
            s.Step(left, 260);
            Check(s.phase == Phase.Wait, "reject a single frame");
            s.Step(left, 290);
            Check(s.phase == Phase.Fight && s.side == 1, "left fish needs D");
            s.Step(right, 320);
            s.Step(right, 480);
            s.Step(right, 600);
            Check(s.side == -1, "right fish needs A");
            s.Step(middle, 640);
            s.Step(middle, 700);
            s.Step(middle, 900);
            Check(s.side == 0, "straight");
            s.Step(middle, 1350);
            Check(s.side != 0, "change angle on stalled gauge");
            s.Step(blank, 1460);
            Check(s.phase == Phase.Wait && s.side == 0, "release when gone");
            s.Stop("stop");
            Check(!s.Active, "stop");
            s = Hook(blank, false);
            s.Step(left, 250);
            s.Step(left, 310);
            Check(s.phase == Phase.Wait, "manual reel");
            s = Hook(blank, true);
            s.Step(left, 250);
            s.Step(left, 310);
            s.Step(left, 181000);
            Check(!s.Active, "timeout");
            var r = new Reel();
            for (int i = 0; i < 80; i++)
                Check(r.Update(500 - i * 4, 0, i * 60) == 0, "keep productive angle");
        }

        Console.WriteLine("Passed: " + checks);
    }
}
