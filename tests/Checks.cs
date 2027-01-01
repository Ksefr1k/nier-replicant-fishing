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
            Check(s.side == -1, "right fish needs A: " + s.status + " splash=" + FightVision.Splash(right) + " gauge=" + FightVision.Gauge(right));
            s.Step(middle, 640);
            s.Step(middle, 700);
            s.Step(middle, 900);
            Check(s.side == 0, "straight");
            s.Step(middle, 1350);
            Check(s.side != 0, "change angle on stalled gauge");
            s.Step(blank, 1540);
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
            using (Bitmap low = Scene(4, 540))
            using (Bitmap item = new Bitmap(1920,1080))
            {
                Check(FightVision.Gauge(low) == 4, "four pixels of stamina");
                s = Hook(blank, true);
                s.Step(left, 250);
                s.Step(left, 310);
                for (int t = 400; t < 15600; t += 250)
                {
                    s.Step(low, t);
                    Check(s.phase == Phase.Fight, "stay engaged at low stamina");
                }
                using (Graphics canvas = Graphics.FromImage(item))
                {
                    canvas.Clear(Color.Gray);
                    canvas.FillRectangle(Brushes.Black, 0, 435, 1920, 205);
                    canvas.FillRectangle(Brushes.White, 820, 492, 280, 20);
                    canvas.FillRectangle(Brushes.White, 760, 561, 400, 23);
                    canvas.FillEllipse(Brushes.White, 1690, 551, 52, 52);
                }
                Check(Vision.Report(item)==1, "long item message");
                Check(s.Step(item,16000)==Act.None && s.phase==Phase.Close, "release on loot");
                Check(s.Step(item,16100)==Act.Dismiss, "dismiss loot");
                s.Step(item,17000);
                s.Step(blank,17400);
                Check(s.phase==Phase.Close, "wait through brief occlusion");
                Check(s.Step(item,17600)==Act.Dismiss, "retry after occlusion");
                s.Step(blank,18600);
                Check(s.phase==Phase.Open && s.hits==0, "resume without counting junk");
            }
            using (var hud = new Bitmap(1920,1080))
            {
                using (var g = Graphics.FromImage(hud))
                {
                    g.Clear(Color.Gray);
                    g.FillRectangle(Brushes.Black,1650,833,165,3);
                    g.FillRectangle(Brushes.Black,1650,1023,165,3);
                    g.FillEllipse(Brushes.White,1738,923,12,12);
                }
                Check(Vision.WalkingHud(hud) && !Vision.WalkingHud(blank), "walking HUD");
                s = new Session();
                s.Begin(0);
                for (int t = 0; t < 3700; t += 250)
                    Check(s.Step(hud,t) == Act.None, "never walk on startup");

                for (int mode = 0; mode < 4; mode++)
                {
                    s = Hook(blank, true);
                    s.returnToShore = mode != 2;
                    s.Step(left,260);
                    s.Step(left,300);
                    s.Step(blank,600);
                    int steps = 0;
                    for (int t = 700; t < 12000; t += 100)
                    {
                        if (s.Step(mode == 3 ? blank : hud,t) == Act.Forward)
                        {
                            steps++;
                            if (mode == 1) s.Stop("stop");
                        }
                    }
                    Check(steps == (mode == 0 ? 4 : mode == 1 ? 1 : 0), "bounded recovery " + mode);
                    if (mode < 2) Check(!s.Active, "stop after recovery");
                }
            }

            using (var sand = new Bitmap(1920,1080))
            {
                using (var g = Graphics.FromImage(sand))
                {
                    g.Clear(Color.Tan);
                    g.FillEllipse(Brushes.Red,1163,667,6,6);
                }
                var lure = new Tracker();
                var sardine = new Tracker();
                var strong = new Tracker();
                for (int t = 0; t <= 600; t += 50)
                {
                    Check(lure.Update(sand,t,3,3) == null, "stable float");
                    sardine.Update(sand,t,3,5);
                    strong.Update(sand,t,1,3);
                }
                Check(lure.earlyOnSand && !sardine.earlyOnSand && !strong.earlyOnSand, "sand lure only");
                using (var g = Graphics.FromImage(sand))
                {
                    g.Clear(Color.Tan);
                    g.FillEllipse(Brushes.Red,1163,671,6,6);
                }
                Check(lure.Update(sand,650,3,3) != null, "early desert bite");
                Check(sardine.Update(sand,650,3,5) == null, "other bait waits");
                Check(strong.Update(sand,650,1,3) == null, "explicit strong timing");
                Check(!Vision.Sand(left,new PointF(1166,670)), "normal water");
            }

            var r = new Reel();
            for (int i = 0; i < 80; i++)
                Check(r.Update(500 - i * 4, 0, i * 60) == 0, "keep productive angle");
        }

        Console.WriteLine("Passed: " + checks);
    }
}
