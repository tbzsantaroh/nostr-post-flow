# no — One-line Nostr posting for Flow Launcher

[日本語](README.md)

Press a shortcut key from anywhere and the input box opens — post to Nostr
in the fastest possible way.

This plugin was built 100% with generative AI.

A Flow Launcher plugin that does exactly one thing: type one line, press
Enter, and it posts to Nostr (kind 1). No timeline, no reactions, no replies.

Open Flow Launcher, type **`no <text>`**, and press Enter to post.
This is the successor to the Command Palette version
([nostr-post-cmdpal](https://github.com/tbzsantaroh/nostr-post-cmdpal));
the posting code is shared.

## Features

- One-line posting only. Type `no <text>`, press Enter, Flow Launcher closes,
  and a notification reports the result, e.g. "投稿しました (n/m リレー)"
  (posted to n of m relays)
- Assign a Custom Query Hotkey that opens Flow Launcher with `no ` already
  typed, and you can post directly from any app (assigned by the user;
  see "Recommended settings")
- Posting relays editable both in the settings panel and in a plain text file
- Body limit of 10,000 characters (guards against accidental pastes).
  Newlines, tabs, and control characters from pasting are replaced with
  spaces. The candidate title is truncated to 80 characters and shows the
  character count
- The client tag will be added at final submission (empty during testing)
- The secret key is stored in Windows Credential Manager, never in a file.
  The settings input is masked (PasswordBox)

## Status (as of 2026-12-26)

- First version. Building and posting on a real device are yet to be verified
- Not yet listed in the plugin store. Distribution will be a zip on
  GitHub Releases
- No code signing, developer mode, or MSIX registration required
  (the plugin is loaded from a folder)

## Installation

Requirements: Windows 10/11 and [Flow Launcher](https://www.flowlauncher.com/).

1. If Flow Launcher is already installed, skip this step. Otherwise install
   it from the official site or with
   `winget install --id Flow-Launcher.Flow-Launcher --source winget`,
   and check that Alt+Space opens it
2. Download the release zip (link to be added when ready). Before store
   listing, install manually with `pm install <zip URL or local path>`
3. Open Flow Launcher settings → Plugins → no and register your secret key
   (testing with a throwaway account is recommended)

## Recommended settings

The plugin cannot preset a hotkey. Assign one in Flow Launcher settings.

- Register `no ` (with a trailing space) in Custom Query Hotkeys and assign
  the recommended key `Ctrl+Alt+N` to open the posting input from any app

If the recommended key conflicts with another app or command, pick a
different combination.

## Where the key is stored

Register the secret key (`nsec1...` or 64-digit hex) from the settings panel.
It is stored in Windows Credential Manager and never written to a file —
the same place the posting CLI [nos](https://github.com/PlebOne/nos) uses,
shared with the Command Palette version (target name `NostrPostCmdPal/nsec`).
The key is never put into Flow Launcher's settings JSON.

Note: a key in Credential Manager can also be read by other processes
running as the same Windows user. That is the trade-off of keeping a key on
the PC; if that bothers you, use a remote-signing (NIP-46) client instead.

Key switching and deletion are also in the settings panel. Switching means
pasting a different secret key and overwriting the stored one; multiple
accounts are not kept. Deletion asks for confirmation, then removes the key
from Credential Manager. To delete manually, remove `NostrPostCmdPal/nsec`
in Windows Credential Manager or run `cmdkey /delete:NostrPostCmdPal/nsec`.
Uninstalling the plugin leaves the key and the relay settings file in place;
delete them as above if you want them gone.

## Usage

1. Open Flow Launcher (Alt+Space by default)
2. Type `no <text>` (the candidate and character count appear)
3. Press Enter to post. A notification reports "投稿しました (n/m リレー)"

Posting relays can be changed in the settings panel, one per line. The
defaults match eHagaki/Rabbit (four relays confirmed to show up on Rabbit's
Japanese timeline): `wss://nos.lol`, `wss://relay-jp.nostr.wirednet.jp`,
`wss://yabu.me`, `wss://r.kojira.io`.

The source of truth for relays is `nostr-post-cmdpal.relays.txt` in the user
profile folder (one relay per line, `#` lines are comments, shared with the
Command Palette version). It is created with the defaults if missing.
Saving in the settings panel writes back to this file, and manual edits take
effect the next time the panel opens and at posting time. If the file already
exists, default changes are not applied automatically; edit the file by hand.

## Building

Generate the icon, then `dotnet build -c Release` (.NET 9 / Windows).

```powershell
python scripts/generate-assets.py
dotnet build Flow.Launcher.Plugin.NostrPost -c Release
```

The icon source is a transparent PNG kept as base64 text at
`Flow.Launcher.Plugin.NostrPost/Images/icon.png.b64`;
`scripts/generate-assets.py` restores it to `Images/icon.png`
(the generated file is not committed).

Zip the output folder (`plugin.json`, the DLL, dependency DLLs, and
`Images/icon.png`) to make the distributable package. Include the native
Secp256k1.Net DLL as well.

## Not yet verified

- Building, loading, and posting on a real device
- Whether Custom Query Hotkeys can open with `no ` pre-typed (needs a
  real-device check)
- Plugin store review requirements for a plugin handling a secret key

## Dependencies

- Flow.Launcher.Plugin (Flow Launcher plugin SDK)
- Secp256k1.Net (BIP-340 Schnorr signing)

## Acknowledgements

Thanks to the following projects, which this plugin learned from:

- [eHagaki](https://github.com/Lokuyow/ehagaki): posting flow, default relays,
  character-count handling, and the client-tag idea
- [Rabbit](https://syusui-s.github.io/rabbit/): confirming visibility on the
  Japanese timeline
- [nos](https://github.com/PlebOne/nos): storing the key in Windows
  Credential Manager
- [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher) and launcher
  extension examples such as
  [EverythingCommandPalette](https://github.com/lin-ycv/EverythingCommandPalette):
  extension structure and distribution

## License

MIT License. See [LICENSE](LICENSE).
