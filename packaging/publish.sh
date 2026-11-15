#!/usr/bin/env bash
# Builds a framework-dependent Linux release of Black Holes And Ass Steriods.
# Usage: bash packaging/publish.sh [outdir]   (default: <repo>/dist/black-holes-and-ass-steriods)
# No RuntimeIdentifier: a RID gives NU1101 on Fedora's SDK; the user installs the .NET 10 runtime.
set -euo pipefail

repo="$(cd "$(dirname "$(readlink -f "${BASH_SOURCE[0]}")")/.." && pwd)"
out="${1:-$repo/dist/black-holes-and-ass-steriods}"
out="$(realpath -m -- "$out")"

if [ "$out" = "/" ]; then
    echo "publish.sh: refusing to use / as the output folder" >&2
    exit 2
fi
if [ "$out" = "$(realpath -m -- "$HOME")" ]; then
    echo "publish.sh: refusing to use \$HOME ($out) as the output folder" >&2
    exit 2
fi
if [ -e "$out" ] && [ ! -d "$out" ]; then
    echo "publish.sh: $out exists and is not a directory" >&2
    exit 2
fi
if [ -d "$out" ] && [ -n "$(ls -A -- "$out")" ] && [ ! -e "$out/.bhas-release" ]; then
    echo "publish.sh: $out is not empty and has no .bhas-release marker; refusing to empty it" >&2
    exit 2
fi

if [ -d "$out" ]; then
    find "$out" -mindepth 1 -maxdepth 1 -exec rm -rf -- {} +
fi
mkdir -p "$out"

dotnet publish "$repo/src/BlackHolesAndAssSteriods/BlackHolesAndAssSteriods.csproj" \
    -c Release -o "$out" -p:NuGetAudit=false --disable-build-servers

shopt -s nullglob
for rid in "$out"/runtimes/*/; do
    name="$(basename "$rid")"
    case "$name" in
        linux-*) ;;
        *) rm -rf -- "$rid" ;;
    esac
done
shopt -u nullglob

chmod +x "$out/black-holes-and-ass-steriods" "$out/install-desktop.sh"
touch "$out/.bhas-release"
echo "$out"
