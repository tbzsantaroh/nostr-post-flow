# no — One-line Nostr posting for Flow Launcher

[日本語](README.md)

Press a shortcut key from anywhere and the input box opens — post to Nostr
in the fastest possible way.

This plugin was built 100% with generative AI.

A Flow Launcher plugin that does exactly one thing: type one line, press
Enter, and it posts to Nostr (kind 1). No timeline, no reactions, no replies.

Open Flow Launcher, type **`no <text>`**, and press Enter to post.
This is the successor to the Command Palette version
([nostr-post-cmdpal](https://github.com/tbzsantaroh/nostr-post-cmdpal)).

## Features

- One-line posting only. Type `no <text>`, press Enter, Flow Launcher closes,
  and no notification appears when every relay accepts the post.
  A notification appears only when some relays do not accept it,
  e.g. "投稿しました (n/m リレー)" (posted to n of m relays),
  with the failed relay names and reasons
- Assign a Custom Query Hotkey that opens Flow Launcher with `no ` already
  typed, and you can post directly from any app (assigned by the user;
  see "Recommended settings")
- Posting relays editable both in the settings panel and in a plain text file
- Body limit of 10,000 characters (guards against accidental pastes).
  Newlines, tabs, and control characters from pasting are replaced with
  spaces. The candidate title is truncated to 80 characters and shows the
  character count
- The secret key is stored in Windows Credential Manager, never in a file.
  The settings input is masked (PasswordBox)

## Installation

Requirements: Windows 10/11 and [Flow Launcher](https://www.flowlauncher.com/).

1. If Flow Launcher is already installed, skip this step. Otherwise install
   it from the official site or with
   `winget install --id Flow-Launcher.Flow-Launcher --source winget`,
   and check that Alt+Space opens it
2. Install the plugin zip with `pm install <zip URL or local path>`
3. Open Flow Launcher settings → Plugins → no and register your secret key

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
running as the same Windows user. If that bothers you, use a remote-signing (NIP-46) client instead.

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
3. Press Enter to post. No notification appears when every relay accepts it

Posting relays can be changed in the settings panel, one per line. The defaults are: `wss://relay-jp.nostr.wirednet.jp`,
`wss://yabu.me`, `wss://r.kojira.io`.

Relay settings are stored in `nostr-post-cmdpal.relays.txt` in the user
profile folder (one relay per line, `#` lines are comments, shared with the
Command Palette version). It is created with the defaults if missing.
Saving in the settings panel writes back to this file, and manual edits take
effect the next time the panel opens and at posting time. If the file already
exists, default changes are not applied automatically; edit the file by hand.

## Troubleshooting

With Google Japanese Input, the conversion candidate window may flicker and
disappear in the Flow Launcher search box. This happens with Flow Launcher
itself, not with this plugin. The cause is unclear, but switching to
Microsoft IME with Win+Space and then back to Google Japanese Input fixed it
in one case. Microsoft IME did not show the problem.

## Building

Generate the icon, then `dotnet build -c Release` (.NET 9 / Windows).

```powershell
python scripts/generate-assets.py
dotnet build Flow.Launcher.Plugin.NostrPost -c Release
```

Zip the output folder (`plugin.json`, the DLL, dependency DLLs, and
`Images/icon.png`). Include the native
Secp256k1.Net DLL as well.

## Dependencies

- Flow.Launcher.Plugin (Flow Launcher plugin SDK)
- Secp256k1.Net (BIP-340 Schnorr signing)

## Acknowledgements

Thanks to the following projects, which this project learned from:

- [eHagaki](https://github.com/Lokuyow/ehagaki)
- [Rabbit](https://syusui-s.github.io/rabbit/)
- [nos](https://github.com/PlebOne/nos)
- [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher)
- [EverythingCommandPalette](https://github.com/lin-ycv/EverythingCommandPalette)

## License

MIT License. See [LICENSE](LICENSE).
