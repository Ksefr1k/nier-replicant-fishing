using System;
using System.Drawing;
using System.Drawing.Imaging;

// Coordinates relative to the 1920 x 1080 layout. Direction is the desired
// keyboard input, not the position of the fish. -1 = A, 0 = center, 1 = D.
static class FightVision
{
    public static unsafe int Gauge(Bitmap image)
    {
        var box = new Rectangle(570, 990, 752, 52);
        var data = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppRgb);
        try
        {
            int best = -1, thinRows = 0, thinWidth = 0;
            for (int y = 15; y <= 35; y++)
            {
                byte* line = (byte*)data.Scan0 + box.Y * data.Stride + box.X * 4 + y * data.Stride;
                int blue = 0, start = -1, end = 0, rail = 0;
                for (int x = 18; x < 736; x += 3)
                {
                    byte* p = line + x * 4;
                    if (p[0] > 59 && p[0] > p[1] + 24 && p[0] > p[2] + 26)
                    {
                        if (start < 0)
                            start = x;
                        end = x;
                        blue++;
                    }

                    // Both near-black outlines must span most of the bar.
                    if (p[1 - 8 * data.Stride] < 54 && p[1 + 8 * data.Stride] < 54)
                        rail++;
                }

                // Near zero the blue fill can be only 1-9 px wide. Confirm it
                // on adjacent scan lines and require the dark gauge frame.
                if (rail >= 160 && blue <= 5 && end < 36)
                {
                    int width = 0;
                    for (int x = 16; x < 34; x++)
                    {
                        byte* p = line + 4 * x;
                        if (p[0] > 80 && p[0] > p[1] + 45 && p[0] > p[2] + 45)
                            width++;
                    }
                    if (width > 0) { thinRows++; thinWidth = Math.Max(thinWidth, width); }
                }
                if (blue >= 4 && start < 46 && blue * 3 >= (end - 18) * 0.90 && rail >= 145)
                    best = Math.Max(best, end - 18);
            }

            return best < 0 && thinRows >= 2 ? thinWidth : best;
        }
        finally
        {
            image.UnlockBits(data);
        }
    }

    public static unsafe int Splash(Bitmap image)
    {
        var box = new Rectangle(120, 105, 1680, 555);
        var d = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppRgb);
        try
        {
            // On sand, the ring can sit below the normal water search area.
            int best = 27, position = 0;
            // Seek a compact bright patch above the rod, surrounded by darker water.
            for (int y = 44; y < box.Height - 44; y += 16)
                for (int x = 80; x < box.Width - 80; x += 24)
                {
                    int score = 0;
                    for (int j = -32; j <= 32; j += 8)
                    {
                        byte* row = (byte*)d.Scan0 + box.Y * d.Stride + box.X * 4 + (y + j) * d.Stride;
                        int rim = (row[(x - 80) * 4 + 1] + row[(x + 80) * 4 + 1]) / 2;
                        for (int i = -40; i <= 40; i += 8)
                        {
                            byte* p = row + (x + i) * 4;
                            if (p[1] > 126 && p[1] > rim + 42 && p[0] > 108 && p[2] > 100)
                                score++;
                        }
                    }

                    if (score > best)
                    {
                        best = score;
                        position = x + box.X;
                    }
                }

            if (position == 0)
            {
                // Pick a cluster of golden grains against bright sand.
                int peak = 10;
                for (int y = 228; y < box.Height - 36; y += 24)
                for (int x = 240; x < box.Width - 240; x += 32)
                {
                    int count = 0;
                    for (int j = -36; j <= 36; j += 5)
                    {
                        byte* row = (byte*)d.Scan0 + box.Y * d.Stride + box.X * 4 + (y + j) * d.Stride;
                        for (int i = -48; i <= 48; i += 5)
                        {
                            byte* p = row + (x + i) * 4;
                            if (p[2] >= 232 && p[1] > 184 && p[2] - p[0] > 35) count++;
                        }
                    }
                    if (count > peak) { peak = count; position = x + box.X; }
                }
            }
            return position;
        }
        finally
        {
            image.UnlockBits(d);
        }
    }
}

sealed class Reel
{
    public int Direction { get; private set; }

    int lastGauge = -1, nextProbe, candidate, votes;
    long progress, switched;
    void Switch(int side, long now, int gauge)
    {
        Direction = side;
        lastGauge = gauge;
        progress = switched = now;
        votes = 0;
    }

    public int Update(int gauge, int splash, long now)
    {
        int hint = splash == 0 ? 0 : splash < 775 ? 1 : splash > 1145 ? -1 : 0;
        if (lastGauge < 0)
        {
            Switch(hint, now, gauge);
            return Direction;
        }

        if (gauge <= lastGauge - 3)
        {
            lastGauge = gauge;
            progress = now;
        }

        if (candidate == hint)
            votes++;
        else
        {
            candidate = hint;
            votes = 1;
        }

        if (splash != 0 && votes >= 3 && hint != Direction && now - progress >= 180 && now - switched >= 230)
        {
            Switch(hint, now, gauge);
        }
        else if (now - progress >= 390)
        {
            // If scenery hides the fish, probe the other angles until the bar shrinks.
            int side;
            do
            {
                side = (nextProbe++ % 3) - 1;
            }
            while (side == Direction);
            Switch(side, now, gauge);
        }

        return Direction;
    }
}
