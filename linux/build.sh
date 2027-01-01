#!/bin/sh
set -eu
cd "$(dirname "$0")/.."
out=build/linux
mkdir -p "$out"
compile() {
    mcs -define:LINUX -unsafe -optimize+ -r:System.Drawing -r:System.Windows.Forms src/*.cs linux/X11.cs "$@"
}
compile -main:Checks tests/Checks.cs -out:build/checks-linux.exe
mono build/checks-linux.exe
compile -target:winexe -win32icon:assets/Fishing.ico -out:"$out/NieR-Fishing.exe"
cp assets/Fishing.ico linux/start.sh linux/README.md "$out/"
chmod +x "$out/start.sh"
if [ "${1:-}" = --test ]; then
    compile -main:LinuxTest linux/Smoke.cs -out:"$out/smoke.exe"
    FISHING_TEST_XVFB=1 XDG_SESSION_TYPE=x11 XDG_CONFIG_HOME="$(pwd)/build/test-config" xvfb-run -a -s "-screen 0 1600x900x24" mono "$out/smoke.exe"
fi
tar -czf build/NieR-Fishing-linux-x11.tar.gz -C build linux/NieR-Fishing.exe linux/Fishing.ico linux/start.sh linux/README.md
