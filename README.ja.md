# no — Nostr一行投稿 Flow Launcherプラグイン

[English](README.md)

どこからでもショートカットキーで入力欄が開いて、最速で投稿できます。

このプラグインは100%生成AIで作りました。

Flow Launcherから、文章を一行打って Nostr (kind 1) へ投稿するだけのプラグインです。
閲覧・リアクション・リプライ等の機能は入れていません。

Flow Launcherを開いて **`no 本文`** と打ち、Enterで投稿できます。
コマンドパレット版「no」（[nostr-post-cmdpal](https://github.com/tbzsantaroh/nostr-post-cmdpal)）
からの移行版です。

## 機能

- 一行投稿だけ。`no 本文` と打ってEnter、投稿後はFlow Launcherが閉じ、
  全リレーへ届いたときは通知しません。一部のリレーへ届かなかったときだけ、
  「投稿しました (n/m リレー)」と通知し、届かなかったリレー名と理由も表示します
- Flow Launcherの「Custom Query Hotkeys」で `no ` を入力済みにして開く
  ホットキーを割り当てれば、どのアプリからでも直接投稿できます
  （割り当ては利用者が行います。下記「インストールから投稿まで」を参照してください）
- 投稿先リレーを設定パネルと設定ファイルの両方で変更できる
- 本文は上限10,000文字（誤貼り付け防止）。貼り付けで混ざった改行・タブ・制御文字は
  空白に置き換わります。候補表示は80文字で切り詰め、文字数も表示します
- 秘密鍵はWindows資格情報マネージャーに保存し、ファイルには書きません。
  設定パネルの入力欄は伏せ字（PasswordBox）

## インストールから投稿まで

前提: Windows 10/11。

### 1. Flow Launcherを入れる

既に入っている人は、この手順を飛ばしてください。
入っていない場合は[公式サイト](https://www.flowlauncher.com/)か
`winget install --id Flow-Launcher.Flow-Launcher --source winget`
でインストールし、Alt+Spaceで開くか確認してください。

![Flow Launcherを開いたところ](docs/images/ja/01-flow-launcher.png)

### 2. プラグインを入れる

Flow Launcherを開いて `pm install nostr` と打ち、Enterでインストールしてください。
プラグインストアに載っていない場合は、[Releases](https://github.com/tbzsantaroh/nostr-post-flow/releases)
のzipのURLを指定して `pm install <zipのURL>` でも入れられます。

![pm install nostr と打ったところ](docs/images/ja/02-pm-install.png)

### 3. 秘密鍵を登録する

Flow Launcherの設定 → プラグイン → no を開き、秘密鍵（`nsec1...`）を
貼り付けて保存してください。入力欄は伏せ字で、鍵はWindows資格情報
マネージャーに保存されます。

![設定画面で秘密鍵を登録するところ](docs/images/ja/03-settings-key.png)

### 4. ショートカットキーを割り当てる

ホットキーはプラグイン側では指定できません。Flow Launcherの設定 →
ホットキー → Custom Query Hotkeysに `no `（末尾スペース付き）を登録し、
推奨キー `Ctrl+Alt+N` を割り当ててください。どのアプリを使っていても、
このキーで投稿入力を開けます。

![Custom Query Hotkeysに no を登録したところ](docs/images/ja/04-custom-query-hotkey.png)

推奨キーが他のアプリやコマンドと衝突する場合は、別の組み合わせに変えてください。

### 5. 投稿する

`Ctrl+Alt+N` で開いて本文を打ち、Enterで投稿できます。
ホットキーを割り当てていない場合は、Alt+Spaceで開いて `no 本文` と打ってください。

![no 本文と打ったところ](docs/images/ja/05-post-input.png)

全リレーへ届いたときは通知しません。一部のリレーへ届かなかったときだけ、
届かなかったリレー名と理由を通知します。

## 鍵の置き場所

秘密鍵（`nsec1...` または64桁hex）は設定パネルから登録してください。
鍵は Windows 資格情報マネージャー（Credential Manager）に保存され、ファイルには書かれません。
投稿専用CLIの [nos](https://github.com/PlebOne/nos) と同じ置き場所で、
コマンドパレット版と共用します（対象名 `NostrPostCmdPal/nsec`）。
Flow Launcherの設定JSONには鍵を入れません。

注意: 資格情報マネージャーに保存した鍵は、同じ Windows ユーザーで動く他プロセスからも読めます。
気になる場合はリモート署名（NIP-46）方式のクライアントを使ってください。

鍵の切り替えと削除も設定パネルから行えます。
切り替えは別の秘密鍵（nsec）を貼り付けて上書き保存する形で、複数アカウントは保持しません。
削除は確認ダイアログのあと、Windows資格情報マネージャーから消します。
手動で消す場合は、Windows の「資格情報マネージャー」から `NostrPostCmdPal/nsec` を削除するか、
PowerShellで `cmdkey /delete:NostrPostCmdPal/nsec` を実行してください。
プラグインをアンインストールしても鍵とリレー設定ファイルは残るため、消したい場合は上記の方法で消してください。

## 使い方

`Ctrl+Alt+N`（割り当てた場合）で開いて本文を打つか、Alt+Spaceで開いて
`no 本文` と打ってください。本文の候補と文字数が出て、Enterで投稿します。
全リレーへ届いたときは通知しません。

投稿先リレーは設定パネルで1行1件で変更できます。既定は次の3件です。
`wss://relay-jp.nostr.wirednet.jp`, `wss://yabu.me`, `wss://r.kojira.io`。

リレー設定は、ユーザープロファイル直下の設定ファイル
`nostr-post-cmdpal.relays.txt`（1行に1リレー、`#` で始まる行はコメント。
コマンドパレット版と共用）。無ければ既定値で自動作成されます。
設定パネルで保存するとこのファイルへ書き戻され、ファイルを手動で書き換えた場合は
次に設定パネルを開いたときと投稿時に反映されます。既に設定ファイルがある環境では、
既定値の変更は自動では反映されません。その場合は設定ファイルを手で書き換えてください。

## トラブルシューティング

Google日本語入力で入力しているとき、Flow Launcherの検索欄で変換候補が
チラチラして消えることがあります。これはこのプラグインではなく、
Flow Launcher本体とGoogle日本語入力の組み合わせで起きる現象です。
原因はよく分かっていませんが、Win+Spaceで一度Microsoft IMEへ切り替えて
からGoogle日本語入力へ戻すと直ります。再発したときも同じ操作で直りました。
Microsoft IMEではこの現象は起きませんでした。

## ビルド

アイコン生成後に `dotnet build -c Release` してください（.NET 9 / Windows）。

```powershell
python scripts/generate-assets.py
dotnet build Flow.Launcher.Plugin.NostrPost -c Release
```

出力フォルダ（`plugin.json`、DLL、依存DLL、`Images/icon.png`）をzipに固めてください。依存の Secp256k1.Net のネイティブDLLも同梱してください。

## 依存

- Flow.Launcher.Plugin（Flow LauncherプラグインSDK）
- Secp256k1.Net（BIP-340 Schnorr署名）

## 謝辞

作るにあたって、以下のプロジェクトを参考にさせていただきました。ありがとうございます。

- [eHagaki](https://github.com/Lokuyow/ehagaki)
- [Rabbit](https://syusui-s.github.io/rabbit/)
- [nos](https://github.com/PlebOne/nos)
- [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher)
- [EverythingCommandPalette](https://github.com/lin-ycv/EverythingCommandPalette)

## ライセンス

MIT Licenseです。詳細は [LICENSE](LICENSE) を参照してください。
