#!/usr/bin/env bash
# Installs a menu entry for the current user (no root): fills @DIR@ in the .desktop.in with
# this script's absolute folder and writes it to $HOME/.local/share/applications.
set -euo pipefail

dir="$(cd "$(dirname "$(readlink -f "${BASH_SOURCE[0]}")")" && pwd)"
apps="$HOME/.local/share/applications"
mkdir -p "$apps"

content="$(<"$dir/black-holes-and-ass-steriods.desktop.in")"
target="$apps/black-holes-and-ass-steriods.desktop"
printf '%s\n' "${content//@DIR@/$dir}" > "$target"
echo "$target"

command -v update-desktop-database >/dev/null && update-desktop-database "$apps" || true
