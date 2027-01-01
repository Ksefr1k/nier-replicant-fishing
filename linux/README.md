# NieR Fishing · Linux X11 (experimental)

Ubuntu / Debian

    sudo apt install mono-runtime libmono-system-windows-forms4.0-cil libgdiplus libxtst6 util-linux
    sh start.sh

RU • Запускайте из распакованной папки в сеансе X11 без sudo. EXE внутри архива запускается через Mono. Играйте через Steam Proton в окне без рамки 16:9, желательно 1920×1080. Включите английскую раскладку, откройте меню наживки и выберите в помощнике нужный номер строки. Для проверки поставьте лимит 1. Вернитесь в игру и нажмите F8. F7 — подсечка вручную, F9 — стоп. При смене окна помощник останавливается. Для возврата к берегу направьте камеру к воде. Режим может нажать W до четырёх раз. Можно выбрать вываживание без возврата. Wayland и Gamescope не поддерживаются. Проверяйте первые забросы вручную. В самой игре под Proton сборку пока не проверяли.

EN • Extract first and run as a normal user in an X11 session. The bundled EXE runs through Mono. Use Steam Proton, borderless 16:9, preferably 1920×1080, and an English keyboard layout. Select the bait row and set a limit of 1 for the first cast. Focus the game, open the bait menu and press F8. F7 hooks manually, F9 stops. Losing game focus stops automation. Face the water for optional shore return (up to four W taps). Wayland and Gamescope are unsupported. Live gameplay under Proton has not been tested.

Settings / Настройки: ~/.config/nier-fishing/Fishing-v6.ini (XDG_CONFIG_HOME)
X11 window class: steam_app_1113560 or NieR Replicant*.exe. Use xprop WM_CLASS to check.
https://github.com/Ksefr1k/nier-replicant-fishing
