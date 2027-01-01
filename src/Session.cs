using System;
using System.Drawing;

enum Phase
{
    Idle,
    Open,
    Menu,
    Cast,
    Track,
    Wait,
    Fight,
    Close
}

enum Act
{
    None,
    Fish,
    Up,
    Down,
    Accept,
    Strike,
    Dismiss,
    Forward
}

class Session
{
    public bool autoReel = true;
    public bool returnToShore = true;
    bool fought, recovering;
    long hudSince = -1;
    int steps;
    public int side;
    Reel reel;
    long barSeen;
    int barFrames;
    public int target = 3, style, limit = 30, casts, hits, attempts, streak;
    public string status = "Готово к запуску", lastStrike = "—", lastReason = "";
    public string[] history =
    {
        "Нажми F8 у воды или в меню наживки",
        "",
        ""
    };
    public Phase phase;
    public Tracker tracker;
    public long next, castTime, sessionStart;
    long since, changed, previousNav;
    public int dismissAttempt;
    int tries, priorRow, reads, nav, closed, readyFrames;
    long lastPanel;
    bool counted, reported, armedMenu, hooked;
    int rejected, rechecks;
    public bool Active
    {
        get
        {
            return phase != Phase.Idle;
        }
    }

    public void Log(string text)
    {
        history[2] = history[1];
        history[1] = history[0];
        history[0] = text;
    }

    void Go(Phase p, string s, long t, int delay = 0)
    {
        phase = p;
        status = s;
        since = t;
        next = t + delay;
    }

    public void Begin(long t)
    {
        barFrames = side = 0;
        reel = null;
        reported = counted = hooked = false;
        steps = 0;
        fought = recovering = false;
        sessionStart = t;
        rejected = casts = hits = streak = attempts = 0;
        lastStrike = "—";
        lastReason = "";
        history = new string[3];
        Log("Старт   /   строка " + target);
        Open(t, 0);
    }

    public void Stop(string msg)
    {
        Go(Phase.Idle, msg, 0);
        Log(msg);
    }

    void Open(long t, int delay)
    {
        if (casts >= limit)
        {
            Stop("Лимит забросов достигнут");
            return;
        }

        if (streak >= 6)
        {
            Stop("Пауза после 6 попыток без улова");
            return;
        }

        recovering = false;
        hudSince = -1;
        tries = priorRow = reads = nav = readyFrames = 0;
        previousNav = -1000;
        armedMenu = false;
        Go(Phase.Open, "Открываю меню", t, delay);
    }

    void Finish(long t, bool prompt)
    {
        if (casts > 0 && !counted)
        {
            streak++;
            Log(hooked ? "Нет подтверждения улова" : "Поклёвка пропущена");
        }

        Open(t, prompt ? 70 : 240);
        recovering = Active && !prompt && autoReel && returnToShore && (fought || counted);
        fought = false;
    }

    // Only after a verified fight or catch. Wait for walking controls to
    // return, then recheck the prompt between bounded forward taps.
    Act Approach(Bitmap b, long t, bool ready)
    {
        if (ready || !Vision.WalkingHud(b) || FightVision.Gauge(b) >= 0)
        {
            hudSince = -1;
            return Act.None;
        }
        if (hudSince < 0) hudSince = t;
        if (t - hudSince < 350) return Act.None;
        if (steps >= 4)
        {
            Stop("Подойди к воде и нажми F8");
            return Act.None;
        }
        steps++;
        hudSince = -1;
        status = "Возвращаюсь к берегу";
        Log("Шаг к берегу   /   " + steps);
        next = t + 240;
        return Act.Forward;
    }

    public Act Step(Bitmap b, long t, bool manual = false)
    {
        if (!Active || t < next)
            return Act.None;
        long age = t - since;
        int panel = Vision.Report(b);
        if (panel != 0)
        {
            lastPanel = t;
            hudSince = -1;
            barFrames = side = 0;
            reel = null;
            if (!reported)
            {
                reported = true;
                closed = 0;
                Log("Окно результата");
            }

            if (panel >= 2 && !counted && casts > 0)
            {
                hits++;
                counted = true;
                streak = 0;
                Log(panel == 3 ? "Есть улов   /   новый рекорд" : "Есть улов   /   размер и вес");
            }

            if (phase != Phase.Close)
            {
                Go(Phase.Close, panel == 3 ? "Закрываю рекорд" : "Закрываю результат", t, 85);
                return Act.None;
            }

            if (++closed > 18)
            {
                Stop("Проверь клавишу закрытия");
                return Act.None;
            }

            dismissAttempt = closed;
            next = t + (closed <= 5 ? 300 : 620);
            return Act.Dismiss;
        }

        bool ready = Vision.Ready(b);
        readyFrames = ready ? readyFrames + 1 : 0;
        if (phase == Phase.Close)
        {
            if (readyFrames >= 2 || t - lastPanel > 850)
            {
                Finish(t, ready);
                return Act.None;
            }

            return Act.None;
        }

        if (phase == Phase.Open || phase == Phase.Menu)
        {
            int row = Vision.Bait(b);
            if (row == 0)
            {
                if (phase == Phase.Menu)
                {
                    if (age > 1800)
                        Stop("Меню закрылось");
                    return Act.None;
                }

                if (tries == 0 && age > (recovering ? 5500 : 3500))
                {
                    Stop("Открой меню наживки и нажми F8");
                    return Act.None;
                }

                if (tries == 0 && readyFrames >= 2)
                {
                    recovering = false;
                    tries++;
                    changed = t;
                    next = t + 70;
                    return Act.Fish;
                }

                if (tries == 0 && recovering)
                    return Approach(b, t, ready);

                if (tries > 0 && t - changed > 2200)
                {
                    if (readyFrames >= 2 && tries < 3)
                    {
                        tries++;
                        changed = t;
                        next = t + 100;
                        return Act.Fish;
                    }

                    Stop("Открой меню наживки и нажми F8");
                }

                return Act.None;
            }

            if (phase != Phase.Menu)
            {
                Go(Phase.Menu, "Выбираю наживку", t);
                Log("Меню открыто");
            }

            if (t - since > 4200 || nav >= 12)
            {
                Stop("Проверь строку наживки");
                return Act.None;
            }

            if (row < 1)
            {
                reads = 0;
                return Act.None;
            }

            if (row != priorRow)
            {
                reads = 0;
                priorRow = row;
                armedMenu = true;
            }

            reads++;
            if (!armedMenu && t - previousNav < 320)
                return Act.None;
            if (reads < 2)
                return Act.None;
            if (row != target)
            {
                nav++;
                reads = 0;
                previousNav = t;
                armedMenu = false;
                next = t + 62;
                return row < target ? Act.Down : Act.Up;
            }

            fought = recovering = false;
            steps = 0;
            rechecks = 0;
            counted = reported = hooked = false;
            tracker = new Tracker();
            casts++;
            castTime = t;
            Log("Заброс " + casts + "   /   строка " + row);
            Go(Phase.Cast, "Жду поплавок", t, 780);
            return Act.Accept;
        }

        if (autoReel && (phase == Phase.Wait || phase == Phase.Fight))
        {
            int gauge = FightVision.Gauge(b);
            if (gauge >= 0)
            {
                barSeen = t;
                if (++barFrames < 2)
                    return Act.None;
                if (phase != Phase.Fight)
                {
                    fought = true;
                    reel = new Reel();
                    Go(Phase.Fight, "Вываживание", t);
                    Log("Появилась шкала рыбы");
                }
                else if (age > 180000)
                {
                    Stop("Остановлено через 3 минуты вываживания");
                    return Act.None;
                }

                side = reel.Update(gauge, FightVision.Splash(b), t);
                status = "Вываживание   /   " + (side < 0 ? "S + A" : side > 0 ? "S + D" : "S") + "   /   " + Math.Min(100, (gauge + 4) * 100 / 720) + "%";
                return Act.None;
            }

            if (phase == Phase.Fight)
            {
                if (t - barSeen < 170)
                    return Act.None;
                side = 0;
                reel = null;
                rechecks = 1;
                Go(Phase.Wait, "Проверяю улов", t);
                return Act.None;
            }

            barFrames = 0;
        }

        if (phase == Phase.Cast || phase == Phase.Track || phase == Phase.Wait)
        {
            if (readyFrames >= 2 && t - castTime > 2400)
            {
                Finish(t, true);
                return Act.None;
            }

            if (phase == Phase.Wait)
            {
                if (fought && returnToShore && age > 3000 && !ready &&
                    Vision.WalkingHud(b) && Vision.Bait(b) == 0)
                {
                    Finish(t, false);
                    return Act.None;
                }
                if (age > 1400 && rechecks < 1)
                {
                    if (tracker == null)
                        tracker = new Tracker();
                    tracker.Update(b, t, style, target);
                    if (tracker.armed)
                    {
                        rechecks++;
                        Log("Поплавок остался на месте");
                        Go(Phase.Track, "Снова слежу за поплавком", t);
                    }
                }

                if (age > 10000)
                    status = "Жду окно результата или приглашение F";
                if (age > 65000)
                    Stop("Проверь окно игры");
                return Act.None;
            }

            if (phase == Phase.Cast && age < 2600 && Vision.Bait(b) > 0)
            {
                if (age > 1550)
                {
                    casts--;
                    if (++rejected > 2)
                        Stop("Игра не приняла выбор наживки");
                    else
                    {
                        Open(t, 100);
                        Log("Повтор выбора наживки");
                    }
                }

                return Act.None;
            }

            string reason = manual ? "Вручную" : tracker.Update(b, t, style, target);
            if (reason != null)
            {
                barFrames = 0;
                rejected = 0;
                tracker = null;
                attempts++;
                hooked = true;
                lastReason = reason;
                lastStrike = ((t - castTime) / 1000.0).ToString("0.00") + " с";
                Go(Phase.Wait, "Жду результат", t, 0);
                return Act.Strike;
            }

            if (phase == Phase.Cast && tracker.armed)
            {
                rejected = 0;
                if (tracker.earlyOnSand) Log("Песок   /   первый рывок");
                Go(Phase.Track, "Слежу за поплавком", t);
            }
            else if (phase == Phase.Cast && age > 15000)
            {
                status = "Ищу поплавок или окно результата";
                if (age > 65000)
                    Stop("Проверь камеру");
            }
            else if (phase == Phase.Track && age > 48000)
                Stop("Проверь камеру или наживку");
        }

        return Act.None;
    }
}
