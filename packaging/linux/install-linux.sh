#!/usr/bin/env bash
set -euo pipefail

APP_DIR="$HOME/.local/share/IndonesianBeauty"
BIN_DIR="$HOME/.local/bin"
DESKTOP_DIR="$HOME/.local/share/applications"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

echo "Installing Indonesian Beauty (Syubadubin Studios — Ariana Mischa Fadhila)..."
mkdir -p "$APP_DIR" "$BIN_DIR" "$DESKTOP_DIR"
cp -r "$SCRIPT_DIR/app/"* "$APP_DIR/"
chmod +x "$APP_DIR/IndonesianBeauty"
ln -sf "$APP_DIR/IndonesianBeauty" "$BIN_DIR/indonesian-beauty"

cat > "$DESKTOP_DIR/indonesian-beauty.desktop" <<EOF
[Desktop Entry]
Type=Application
Name=Indonesian Beauty
Comment=Dress Your Dreams, Shine Your Style! — Syubadubin Studios
Exec=$APP_DIR/IndonesianBeauty
Icon=$APP_DIR/app-icon.png
Terminal=false
Categories=Game;KidsGame;
EOF

echo "Done! Launch 'Indonesian Beauty' from your application menu or run: indonesian-beauty"
