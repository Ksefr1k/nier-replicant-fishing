using System;
using System.Drawing;
using System.Drawing.Imaging;

// All screen coordinates use the 1080p game layout.
static class Vision
{
    public static int Mean(Bitmap b, int x, int y, int w, int h)
    {
        int n = 0, s = 0;
        for (int j = y; j < y + h; j += 3)
            for (int i = x; i < x + w; i += 4)
            {
                s += b.GetPixel(i, j).G;
                n++;
            }

        return s / n;
    }

    static int Ink(Bitmap b, int x, int y, int w, int h, bool light)
    {
        int n = 0;
        for (int j = y; j < y + h; j += 2)
            for (int i = x; i < x + w; i += 2)
            {
                int g = b.GetPixel(i, j).G;
                if (light ? g > 145 : g < 105)
                    n++;
            }

        return n;
    }

    public static int Bait(Bitmap b)
    {
        if (Mean(b, 445, 203, 220, 25) < 170 || Ink(b, 188, 205, 245, 26, false) < 110 || Mean(b, 604, 266, 48, 30) < 170)
            return 0;
        int best = 17, row = -1, second = 0;
        for (int i = 1; i <= 7; i++)
        {
            int y = 286 + 48 * (i - 1);
            int bg = Mean(b, 604, y - 9, 48, 18);
            if (bg < 170 || Ink(b, 211, y - 11, 200, 22, false) < 40)
                break;
            int contrast = bg - Mean(b, 427, y - 9, 70, 18);
            if (contrast > best)
            {
                second = row < 0 ? 0 : best;
                best = contrast;
                row = i;
            }
            else
                second = Math.Max(second, contrast);
        }

        return best - second >= 6 ? row : -1;
    }

    // Look for both ragged minimap borders and the player marker. The
    // minimap is hidden while reeling, in menus and during the catch animation.
    public static bool WalkingHud(Bitmap b)
    {
        int top = 0, bottom = 0;
        for (int x = 1660; x < 1812; x += 4)
        {
            int a = 255, z = 255;
            for (int j = -3; j <= 3; j++)
            {
                a = Math.Min(a, b.GetPixel(x, 834 + j).G);
                z = Math.Min(z, b.GetPixel(x, 1024 + j).G);
            }
            if (a < 51 && b.GetPixel(x, 847).G > a + 15) top++;
            if (z < 51 && b.GetPixel(x, 1011).G > z + 15) bottom++;
        }
        return top >= 23 && bottom >= 23 && Ink(b, 1726, 911, 39, 38, true) >= 5;
    }

    public static bool Sand(Bitmap b, PointF p)
    {
        int warm = 0;
        for (int dy = -36; dy <= 36; dy += 18)
            for (int dx = -54; dx <= 54; dx += 18)
            {
                Color c = b.GetPixel((int)p.X + dx, (int)p.Y + dy);
                if (c.G > 95 && c.R > c.G + 12 && c.G > c.B + 14) warm++;
            }
        return warm >= 26;
    }

    public static bool Ready(Bitmap b)
    {
        int white = 0;
        for (int y = 130; y < 154; y += 2)
            for (int x = 1620; x < 1644; x += 2)
            {
                Color c = b.GetPixel(x, y);
                if (c.R > 169 && c.G > 169 && c.B > 169)
                    white++;
            }

        return white > 52 && Ink(b, 1649, 129, 120, 28, true) > 65 && Mean(b, 1570, 129, 32, 28) < 117 && Mean(b, 1778, 132, 22, 18) < 123;
    }

    // 1: a short result; 2: the detailed size and weight panel.
    public static int Report(Bitmap b)
    {
        int dark = 0;
        for (int x = 180; x <= 1700; x += 80)
            if (Mean(b, x, 466, 56, 135) < 25)
                dark++;
        // Long item names brighten the middle of the band. Check the
        // margins separately so the text does not hide a valid result.
        if (dark < 18 && (dark < 12 ||
            Mean(b, 185, 460, 365, 155) > 31 ||
            Mean(b, 1370, 460, 285, 155) > 31 ||
            Ink(b, 1670, 535, 90, 100, true) < 45))
            return 0;
        if (Mean(b, 220, 474, 400, 125) > 82 || Mean(b, 1280, 473, 290, 130) > 82)
            return 0;
        if (Mean(b, 255, 360, 360, 62) < 70 && Ink(b, 800, 361, 320, 49, true) > 100 && Ink(b, 690, 430, 540, 95, true) > 175 && Ink(b, 680, 600, 560, 112, true) > 160)
            return 3;
        if (Ink(b, 802, 396, 308, 46, true) > 108 && Mean(b, 235, 385, 385, 56) < 80 && Ink(b, 752, 585, 450, 96, true) > 150)
            return 2;
        if (Ink(b, 802, 484, 310, 47, true) > 90 && Ink(b, 753, 553, 414, 46, true) > 60)
            return 1;
        return 0;
    }

    public static int Rod(Bitmap b)
    {
        int n = 0;
        for (int y = 430; y <= 478; y += 3)
        {
            int x = 1061 + (460 - y) / 2;
            for (int j = x - 20; j <= x + 20; j++)
            {
                int g = b.GetPixel(j, y).G;
                int l = b.GetPixel(j - 5, y).G, r = b.GetPixel(j + 5, y).G;
                if ((g > l + 29 && g > r + 29) || (g < l - 31 && g < r - 31))
                {
                    n++;
                    break;
                }
            }
        }

        return n;
    }

    public static unsafe PointF FloatAt(Bitmap b, PointF last, out int amount)
    {
        int cx = last.IsEmpty ? 1166 : (int)last.X, cy = last.IsEmpty ? 670 : (int)last.Y;
        int radius = last.IsEmpty ? 148 : 32;
        Rectangle box = Rectangle.Intersect(new Rectangle(cx - radius, cy - radius, 2 * radius, 2 * radius), new Rectangle(980, 435, 490, 425));
        BitmapData d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppRgb);
        try
        {
            int best = 0;
            amount = 0;
            PointF pos = PointF.Empty;
            for (int y = 4; y < box.Height - 4; y++)
            {
                byte* l = (byte*)d.Scan0 + box.Y * d.Stride + box.X * 4 + y * d.Stride;
                for (int x = 4; x < box.Width - 4; x++)
                {
                    byte* p = l + x * 4;
                    if (p[2] < 98 || p[2] - p[1] < 40 || p[2] - p[0] < 32 || p[1] > p[0] + 34)
                        continue;
                    int n = 0, sx = 0, sy = 0;
                    for (int j = -4; j <= 4; j++)
                        for (int i = -4; i <= 4; i++)
                        {
                            byte* q = p + j * d.Stride + i * 4;
                            if (q[2] > 85 && q[2] - q[1] >= 40 && q[2] - q[0] > 28 && q[1] - q[0] < 34)
                            {
                                n++;
                                sx += i;
                                sy += j;
                            }
                        }

                    if (n < 4 || n > 53)
                        continue;
                    int score = n * 5 - (Math.Abs(x - radius) + Math.Abs(y - radius)) / 2;
                    if (score > best)
                    {
                        best = score;
                        amount = n;
                        pos = new PointF(x + box.X + (float)sx / n, y + box.Y + (float)sy / n);
                    }
                }
            }

            return pos;
        }
        finally
        {
            b.UnlockBits(d);
        }
    }
}

sealed class Tracker
{
    public PointF last;
    public bool armed;
    public int rod, area;
    public float dip;
    long start = -1, lost = -1, lastSeen;
    int samples, bends;
    float baseY, baseArea, baseRod;
    public bool earlyOnSand { get; private set; }
    public string Update(Bitmap b, long now, int style, int baitRow = 3)
    {
        PointF p = Vision.FloatAt(b, last, out area);
        rod = Vision.Rod(b);
        if (!armed)
        {
            if (p.IsEmpty)
            {
                start = -1;
                samples = 0;
                return null;
            }

            if (start < 0 || Math.Abs(p.Y - last.Y) > 8 || Math.Abs(p.X - last.X) > 10)
            {
                start = now;
                samples = 0;
                baseRod = baseArea = 0;
            }

            last = p;
            samples++;
            baseRod += rod;
            baseArea += area;
            if (now - start >= 330 && samples >= 4)
            {
                armed = true;
                earlyOnSand = style == 3 && baitRow == 3 && Vision.Sand(b, p);
                baseY = p.Y;
                baseArea /= samples;
                baseRod /= samples;
                lastSeen = now;
            }

            return null;
        }

        if (style == 3) style = earlyOnSand ? 0 : 1;
        bool bent = baseRod >= 7 && rod <= baseRod * 0.42;
        bends = bent ? bends + 1 : 0;
        if (!p.IsEmpty)
        {
            dip = p.Y - baseY;
            bool shrunk = area <= baseArea * 0.86;
            float delta = Math.Min(0.35f, Math.Max(0.015f, (now - lastSeen) / 260f));
            lastSeen = now;
            last = p;
            lost = -1;
            if (style == 0 && ((dip >= 1.55f && shrunk) || dip >= 2.7f))
                return "Первый рывок";
            if (dip >= 6.5f && bent)
                return "Изгиб удочки";
            if (dip < 1.6f)
            {
                baseY += (p.Y - baseY) * delta;
                baseArea += (area - baseArea) * delta;
            }

            if (rod > 7)
                baseRod += (rod - baseRod) * delta;
        }
        else
        {
            if (lost < 0)
                lost = now;
            long gap = now - lost;
            if (style == 0 && (bent || gap >= 28))
                return "Поплавок погрузился";
            if (style == 1 && (bent || gap >= 125))
                return bent ? "Изгиб удочки" : "Погружение";
            if (style == 2 && gap >= 80)
                return "Погружение";
        }

        if (style != 2 && bends >= 3)
            return "Изгиб удочки";
        return null;
    }
}
