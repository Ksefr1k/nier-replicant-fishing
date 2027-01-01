using System.Collections.Generic;

partial class Fishing
{
    static readonly Dictionary<string, string> translations = new Dictionary<string, string>
    {
        {
            "Авто · по месту и наживке", "Auto · location and bait"
        },
        { "На песке со строкой 3 — первый рывок", "First nibble on sand with row 3" },
        { "Вываживание + возврат к воде", "Auto reel + return to shore" },
        { "Возвращаюсь к берегу", "Returning to shore" },
        { "Шаг к берегу", "Step toward shore" },
        { "Подойди к воде и нажми F8", "Move closer to the water and press F8" },
        { "Песок   /   первый рывок", "Sand   /   first nibble" },
        {
            "1   Пескожил",
            "1   Lugworm"
        },
        {
            "2   Земляной червь",
            "2   Earthworm"
        },
        {
            "3   Приманка",
            "3   Lure"
        },
        {
            "4   Строка 4",
            "4   Row 4"
        },
        {
            "5   Строка 5",
            "5   Row 5"
        },
        {
            "6   Строка 6",
            "6   Row 6"
        },
        {
            "7   Строка 7",
            "7   Row 7"
        },
        {
            "Автовываживание · S / A / D",
            "Auto reel · S / A / D"
        },
        {
            "Вручную",
            "Manual hook"
        },
        {
            "Выбираю наживку",
            "Selecting bait"
        },
        {
            "Вываживание",
            "Reeling"
        },
        {
            "Готово к запуску",
            "Ready to fish"
        },
        {
            "Для волосозуба (Sandfish) и марлина",
            "For sandfish and blue marlin"
        },
        {
            "Для обычной рыбы",
            "For most fish"
        },
        {
            "Если изгиб удочки не виден",
            "When the rod is hard to see"
        },
        {
            "Есть улов   /   новый рекорд",
            "Catch   /   new record"
        },
        {
            "Есть улов   /   размер и вес",
            "Catch   /   length and weight"
        },
        {
            "Жду окно результата или приглашение F",
            "Waiting for the result or fishing prompt"
        },
        {
            "Жду поплавок",
            "Looking for the float"
        },
        {
            "Жду результат",
            "Waiting for results"
        },
        {
            "Заброс, подсечка и вываживание",
            "Cast, hook and reel"
        },
        {
            "Заброс",
            "Cast"
        },
        {
            "Забросы",
            "Casts"
        },
        {
            "Закрываю результат",
            "Closing results"
        },
        {
            "Закрываю рекорд",
            "Closing record"
        },
        {
            "Закрытие",
            "Dismiss"
        },
        {
            "Запустить через 4 секунды",
            "Start in 4 seconds"
        },
        {
            "Игра не приняла выбор наживки",
            "The game did not accept the bait"
        },
        {
            "Изгиб удочки",
            "Rod bend"
        },
        {
            "Ищу поплавок или окно результата",
            "Looking for the float or results"
        },
        {
            "Клавиша подсечки",
            "Hook key"
        },
        {
            "Когда подсекать",
            "Hook timing"
        },
        {
            "Лимит забросов достигнут",
            "Cast limit reached"
        },
        {
            "Лимит забросов",
            "Cast limit"
        },
        {
            "ЛОВЛЯ ИДЁТ",
            "FISHING"
        },
        {
            "Меню закрылось",
            "Menu closed"
        },
        {
            "Меню открыто",
            "Menu open"
        },
        {
            "Наживка по номеру строки",
            "Bait menu row"
        },
        {
            "Нажми F8 у воды или в меню наживки",
            "Press F8 by the water or in the bait menu"
        },
        {
            "Нет подтверждения улова",
            "Catch not confirmed"
        },
        {
            "Нужен формат 16:9, от 720p до 4K",
            "Use a 16:9 window, 720p to 4K"
        },
        {
            "ОЖИДАНИЕ",
            "STANDBY"
        },
        {
            "Окно результата",
            "Results"
        },
        {
            "Остановить",
            "Stop"
        },
        {
            "Остановлено через 3 минуты вываживания",
            "Stopped after 3 minutes of reeling"
        },
        {
            "Остановлено",
            "Stopped"
        },
        {
            "Открой меню наживки и нажми F8",
            "Open the bait menu and press F8"
        },
        {
            "Открываю меню",
            "Opening bait menu"
        },
        {
            "Отменить запуск",
            "Cancel start"
        },
        {
            "Отпусти игровые клавиши и нажми F8",
            "Release the game keys and press F8"
        },
        {
            "Отпусти A и D",
            "Release A and D"
        },
        {
            "Отпусти S, A и D на клавиатуре",
            "Release S, A and D on the keyboard"
        },
        {
            "Отпусти S, A и D",
            "Release S, A and D"
        },
        {
            "Пауза после 6 попыток без улова",
            "Stopped after 6 unconfirmed catches"
        },
        {
            "Первый рывок",
            "First nibble"
        },
        {
            "Перейди в NieR Replicant и нажми F8",
            "Switch to NieR Replicant and press F8"
        },
        {
            "Повтор выбора наживки",
            "Retrying bait selection"
        },
        {
            "Погружение",
            "Float submerged"
        },
        {
            "Подсечки",
            "Hooks"
        },
        {
            "Подсечь вручную",
            "Manual hook"
        },
        {
            "Поклёвка пропущена",
            "Missed bite"
        },
        {
            "Поплавок остался на месте",
            "Float still visible"
        },
        {
            "Поплавок погрузился",
            "Float submerged"
        },
        {
            "Последние действия",
            "Recent activity"
        },
        {
            "Появилась шкала рыбы",
            "Fish gauge detected"
        },
        {
            "Пробел",
            "Space"
        },
        {
            "Проверь камеру или наживку",
            "Check camera or bait"
        },
        {
            "Проверь камеру",
            "Check camera"
        },
        {
            "Проверь клавишу закрытия",
            "Check the dismiss key"
        },
        {
            "Проверь окно игры",
            "Check game window"
        },
        {
            "Проверь строку наживки",
            "Check the bait row"
        },
        {
            "Проверяю улов",
            "Checking catch"
        },
        {
            "Рыбалка   /   NieR Replicant    •    6.0 beta 4",
            "Fishing   /   NieR Replicant    •    6.0 beta 4"
        },
        {
            "Рыбалка уже запущена",
            "Fishing is already running"
        },
        {
            "Рыбалка",
            "Fishing"
        },
        {
            "Сильная поклёвка",
            "Strong bite"
        },
        {
            "Слежу за поплавком",
            "Watching the float"
        },
        {
            "Снова слежу за поплавком",
            "Watching the float again"
        },
        {
            "Старт",
            "Start"
        },
        {
            "Старт / стоп",
            "Start / stop"
        },
        {
            "Только погружение",
            "Float only"
        },
        {
            "Только подсечка",
            "Hook only"
        },
        {
            "Уловы",
            "Catches"
        },
        {
            "F   ·   действие",
            "F   ·   action"
        },
        {
            "F + S   ·   вместе",
            "F + S   ·   together"
        },
        {
            "S   ·   потянуть назад",
            "S   ·   pull back"
        },
        {
            "Windows не приняла нажатие",
            "Windows blocked the key press"
        },
        {
            "Удержание при подсечке",
            "Hook hold duration"
        },
        {
            "После подсечки",
            "After hooking"
        },
        {
            "Зацепить рыбу в момент поклёвки",
            "Press the hook key when the fish bites"
        },
        {
            "Вернуться к рыбалке",
            "Back to fishing"
        },
        {
            "Настроить клавиши",
            "Key bindings"
        }
    };
    string Translate(string s)
    {
        if (!english)
            return s;
        string v;
        if (translations.TryGetValue(s, out v))
            return v;
        foreach (var kv in translations)
        {
            if (s.StartsWith(kv.Key + " "))
                s = kv.Value + s.Substring(kv.Key.Length);
        }

        return s.Replace("строка ", "row ").Replace(" мс", " ms").Replace(" с", " s");
    }
}
