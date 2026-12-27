#!/usr/bin/env bash
set -euo pipefail

# Build a Debian (.deb) package for Pinger3.
#
# Usage:
#   packaging/linux/build-deb.sh [publish-dir] [version] [output-dir]
#
# When called with no arguments (or only a version), publishes Pinger3 locally
# for linux-x64 (Release, self-contained) and writes the .deb to artifacts/.

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "$SCRIPT_DIR/../.." && pwd)"

APP="pinger3"
EXE="Pinger3"
ARCH="amd64"

if [[ $# -ge 2 ]]; then
    PUBLISH_DIR="$1"
    VERSION="${2#v}"
    OUTPUT_DIR="${3:-$REPO_ROOT/artifacts}"
else
    VERSION="${1:-0.0.0-local}"
    VERSION="${VERSION#v}"
    OUTPUT_DIR="$REPO_ROOT/artifacts"
    PUBLISH_DIR="$(mktemp -d)"
    TEMP_PUBLISH_DIR="$PUBLISH_DIR"

    dotnet publish "$REPO_ROOT/Pinger3/Pinger3.csproj" \
        -c Release \
        -r linux-x64 \
        --self-contained true \
        -p:Version="$VERSION" \
        -p:DebugType=None \
        -p:DebugSymbols=false \
        -o "$PUBLISH_DIR"
fi

if [[ ! -f "$PUBLISH_DIR/$EXE" ]]; then
    echo "Error: expected published binary at '$PUBLISH_DIR/$EXE'" >&2
    exit 1
fi

STAGE_DIR="$(mktemp -d)"
cleanup() {
    rm -rf "$STAGE_DIR"
    if [[ -n "${TEMP_PUBLISH_DIR:-}" ]]; then
        rm -rf "$TEMP_PUBLISH_DIR"
    fi
}
trap cleanup EXIT

ROOT="$STAGE_DIR/${APP}_${VERSION}_${ARCH}"

mkdir -p \
    "$ROOT/DEBIAN" \
    "$ROOT/opt/$APP" \
    "$ROOT/usr/bin" \
    "$ROOT/usr/share/applications" \
    "$ROOT/usr/share/icons/hicolor/32x32/apps" \
    "$ROOT/usr/share/icons/hicolor/256x256/apps" \
    "$ROOT/usr/share/pixmaps"

cp -a "$PUBLISH_DIR/." "$ROOT/opt/$APP/"
find "$ROOT" -type d -exec chmod 0755 {} +
find "$ROOT/opt/$APP" -type f -exec chmod 0644 {} +
chmod 0755 "$ROOT/opt/$APP/$EXE"

ln -s "/opt/$APP/$EXE" "$ROOT/usr/bin/$APP"

install -Dm644 "$REPO_ROOT/Pinger3/Assets/icon.png" \
    "$ROOT/usr/share/icons/hicolor/32x32/apps/$APP.png"
install -Dm644 "$REPO_ROOT/Pinger3/Assets/icon.png" \
    "$ROOT/usr/share/icons/hicolor/256x256/apps/$APP.png"
install -Dm644 "$REPO_ROOT/Pinger3/Assets/icon.png" \
    "$ROOT/usr/share/pixmaps/$APP.png"

install -Dm644 "$SCRIPT_DIR/pinger3.desktop" \
    "$ROOT/usr/share/applications/$APP.desktop"

cat > "$ROOT/DEBIAN/control" <<EOF
Package: $APP
Version: $VERSION
Architecture: $ARCH
Maintainer: GalTeXx
Section: net
Priority: optional
Description: Ping gathering and monitoring tool
Depends: libc6, libfontconfig1, libx11-6, libice6, libsm6
EOF

chmod 0644 "$ROOT/DEBIAN/control"

mkdir -p "$OUTPUT_DIR"
OUT_FILE="$OUTPUT_DIR/${APP}_${VERSION}_${ARCH}.deb"
dpkg-deb --root-owner-group --build "$ROOT" "$OUT_FILE"
echo "Built $OUT_FILE"
