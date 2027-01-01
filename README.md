# <img src="assets/Fishing.png" width="48" alt=""> NieR Fishing

**[Скачать для Windows x64 / Download for Windows x64](https://github.com/Ksefr1k/nier-replicant-fishing/releases/tag/v6.0.0-beta.4)** · [English](#english) · [Сообщить об ошибке / Report an issue](https://github.com/Ksefr1k/nier-replicant-fishing/issues)

Помощник для рыбалки в NieR Replicant ver.1.22474487139… на ПК. Выбирает наживку, следит за поплавком, подсекает и закрывает окно результата. В режиме автовываживания управляет S, A и D по всплеску и шкале рыбы.

![Окно программы на русском](docs/ru.png)

**[Linux X11 · Steam Proton · экспериментальная версия / experimental build](linux/README.md)**

## Первый заброс

1. Распакуйте архив релиза в доступную для записи папку. Закройте старые версии. Запустите NieR-Fishing.exe.
2. В игре выберите управление клавиатурой, 1920 × 1080 и оконный режим без рамки. Оставьте интерфейс включённым. Уберите оверлеи с области ловли.
3. Подойдите к воде. Откройте меню наживки вручную и проверьте номер нужной строки. Программа выбирает по номеру, поэтому перепроверьте его при изменении инвентаря.
4. Для проверки поставьте лимит 1. В режиме «Авто» программа подсекает на первом рывке на песке со строкой 3, в остальных случаях ждёт сильную поклёвку. Для волосозуба, голубого марлина и гигантского сома с карпом попробуйте «Первый рывок».
5. В игре нажмите **F8**. Направьте камеру к воде и отпустите W, S, A и D. В режиме «Вываживание + возврат к воде» после борьбы или улова возможны до четырёх нажатий W по 90 мс, если видна мини-карта и нет подсказки F. После проверки увеличьте лимит. При зажатом Shift кнопки минуса и плюса меняют его на 10.

| Клавиша | Действие |
| --- | --- |
| F8 | Начать или остановить серию |
| F7 | Подсечь вручную в ожидании поклёвки |
| F9 или Esc | Остановить. Esc также обрабатывает сама игра |
| Alt+Tab | Остановить при потере фокуса |

Клавиша подсечки срабатывает один раз при поклёвке. По умолчанию это S на 180 мс. Менять её можно в меню «Настроить клавиши». Автовываживание отдельно удерживает S и добавляет A или D при видимой шкале. Если хотите тянуть рыбу самостоятельно, выберите «Только подсечка».

## Если что-то пошло не так

- **Не видит наживку.** Откройте меню вручную, дождитесь конца анимации и нажмите F8. Проверьте раскладку интерфейса и масштаб.
- **Срывается рыба.** Проверьте режим поклёвки, наживку и уровень навыка рыбалки в игре. Попробуйте обычную камеру и отключите фильтры изображения. Трейнер не требуется.
- **Шесть попыток без подтверждённого улова.** Помощник остановится. Счётчик учитывает окно размера и веса либо рекорда и может пропустить улов, если окно быстро исчезло.
- **Клавиши не работают.** Игра должна быть активна. Запустите оба приложения с обычными правами. Если игра реагирует на другие клавиши, настройте их в меню.

Автовываживание экспериментальное. Проверены кадры с игрой, отдельные изображения шкалы и смоделированные движения. В beta 3 исправлена потеря последних пикселей шкалы. Если окно результата остаётся открытым, после трёх попыток программа чередует выбранную клавишу и F либо Enter. Полный цикл новой версии в игре ещё не проверен. Основная разметка рассчитана на 1080p. Другие размеры 16:9 от 720p до 4K масштабируются экспериментально. Распознавание зависит от камеры, частоты кадров, освещения и языка интерфейса игры.

Программа обрабатывает видимую область окна на компьютере и отправляет нажатия клавиш. Кадры не записывает, по сети ничего не передаёт, память игры и сохранения не меняет. Настройки сохраняет рядом с EXE в Fishing-v6.ini. Сборка без цифровой подписи. Используйте в одиночной игре с учётом правил игры и платформы.

## English

An unofficial Windows fishing assistant for NieR Replicant ver.1.22474487139… with Russian and English controls. It selects a bait row, watches the float, hooks the fish and dismisses results. **Auto reel is experimental.** It holds S and steers with A or D using the splash position and changes in the fish stamina gauge. No trainer required.

![English interface](docs/en.png)

1. Extract the release ZIP into a writable folder, close older versions and run NieR-Fishing.exe. Select EN at the top.
2. Use keyboard controls, visible HUD and preferably 1920 × 1080 borderless mode. Disable overlays. Keep the game in the foreground.
3. Open the bait menu and match the **row number** to your inventory. Start with a cast limit of 1. Auto uses the first nibble on sand with row 3 and waits for a strong bite otherwise. Select First nibble for sandfish, blue marlin and giant catfish with carp.
4. In the game, press **F8** to start or stop. Keep the camera facing the water. Return to shore taps W up to four times for 90 ms after a fight or catch if the minimap returns without the F prompt. **F7** hooks manually while waiting. **F9**, Esc or switching away stops automation. Esc also reaches the game.
5. The hook key is a single press (S for 180 ms by default). Change it under Key bindings. Select Hook only to reel manually. Auto reel expects standard S/A/D movement.

After six attempts without a detected catch panel the app stops. Counters are estimates. If a cast fails, check bait, hook timing, fishing skill and camera position. For menu recognition issues open the bait menu manually before F8. Other 16:9 sizes from 720p to 4K use experimental scaling. The UI was tuned on Russian gameplay. Detection can vary with language, lighting and frame rate.

Tested on recorded frames, still images and simulated gauge changes. Beta 3 tracks the last few stamina pixels and retries persistent result dialogs with an alternate key (F or Enter) after three attempts. A complete live run of this build is still pending. This unsigned standalone program processes screen pixels locally and sends keyboard input. It saves only preferences in Fishing-v6.ini beside the executable. No network access, game memory access or save editing. Use in single-player according to game and platform rules.

## Сборка / Build

Windows 10/11 x64, .NET Framework 4.8. Run **build.cmd** from the source directory. It uses the Windows .NET Framework compiler, runs synthetic tests without sending keys and creates build/NieR-Fishing.exe. No NuGet packages required. The Windows icon includes ten sizes from 16 to 256 px. To regenerate it, compile assets/Artwork.cs separately with the same compiler and run the resulting program from the repository root.

For bug reports include resolution, bait row, hook mode and the last action shown. Crop private information out of any screenshots.

Unofficial fan project. No game assets included. NieR and related marks belong to their respective owners.

