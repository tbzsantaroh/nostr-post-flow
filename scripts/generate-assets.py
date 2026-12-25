#!/usr/bin/env python3
"""アイコン原画 (base64テキスト) から Images/icon.png を復元する。

透過PNG原画をバイナリのままリポジトリへ入れないため、
Flow.Launcher.Plugin.NostrPost/Images/icon.png.b64 として保持している。
ビルド前にこのスクリプトを実行すること (要Python標準ライブラリのみ)。
"""
import base64
from pathlib import Path

root = Path(__file__).resolve().parent.parent
images = root / "Flow.Launcher.Plugin.NostrPost" / "Images"
data = base64.b64decode((images / "icon.png.b64").read_text())
(images / "icon.png").write_bytes(data)
print(f"wrote {images / 'icon.png'} ({len(data)} bytes)")
