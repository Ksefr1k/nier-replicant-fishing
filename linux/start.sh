#!/bin/sh
set -eu
cd "$(dirname "$0")"
if [ "${XDG_SESSION_TYPE:-}" = wayland ] || [ -z "${DISPLAY:-}" ]; then
    echo "Нужен сеанс X11 / Log in to an X11 desktop first." >&2
    exit 1
fi
command -v mono >/dev/null || { echo "Install Mono / Установите Mono (README.md)" >&2; exit 1; }
config="${XDG_CONFIG_HOME:-$HOME/.config}/nier-fishing"
mkdir -p "$config"
exec flock -n -E 2 "$config/session.lock" mono ./NieR-Fishing.exe
