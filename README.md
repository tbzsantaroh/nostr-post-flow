# no — Nostr一行投稿 Flow Launcherプラグイン

[English](README.en.md)

どこからでもショートカットキーで入力欄が開いて、最速で投稿できます。

このプラグインは100%生成AIで作りました。

Flow Launcherから、文章を一行打って Nostr (kind 1) へ投稿するだけのプラグイン。
閲覧・リアクション・リプライ等の機能は入れていない。

Flow Launcherを開いて **`no 本文`** と打ち、Enterで投稿できる。
コマンドパレット版「no」（[nostr-post-cmdpal](https://github.com/tbzsantaroh/nostr-post-cmdpal)）
からの移行版で、投稿処理は共通。

## 機能

- 一行投稿だけ。`no 本文` と打ってEnter、投稿後はFlow Launcherが閉じ、
  結果は通知で「投稿しました (n/m リレー)」と出る
- Flow Launcherの「Custom Query Hotkeys」で `no ` を入力済みにして開く
  ホットキーを割り当てれば、どのアプリからでも直接投稿できる
  （割り当ては利用者が行う。下記「推奨設定」参照）
- 投稿先リレーを設定パネルと設定ファイルの両方で変更できる
- 本文は上限10,000文字（誤貼り付け防止）。貼り付けで混ざった改行・タブ・制御文字は
  空白に置き換わる。候補表示は80文字で切り詰め、文字数も表示する
- 投稿イベントのclientタグは最終提出時に入れる（テスト中は空）
- 秘密鍵はWindows資格情報マネージャーに保存し、ファイルには書かない。
  設定パネルの入力欄は伏せ字（PasswordBox）

## 現在の状態（2026-12-26時点）

- 初版。実機でのビルド・投稿確認はこれから
- プラグインストアへの掲載はまだ。配布はzipをGitHub Releaseへ置く形を予定
- 署名・開発者モード・MSIX登録は不要（プラグインフォルダに置いて読み込まれる形）

## インストール

前提: Windows 10/11 と [Flow Launcher](https://www.flowlauncher.com/)。

1. Flow Launcherが既に入っている人は、この手順を飛ばしてよい。
   入っていない場合は公式サイトか `winget install --id Flow-Launcher.Flow-Launcher --source winget`
   でインストールし、Alt+Spaceで開くか確認する
2. リリースzip（用意できたらここにリンクを置く）をダウンロードする。
   掲載前は `pm install <zipのURLまたはローカルパス>` で手動インストールできる
3. Flow Launcherの設定 → プラグイン → no を開き、秘密鍵を登録する
   （捨てアカウントでのテスト推奨）

## 推奨設定

ホットキーはプラグイン側では指定できない。Flow Launcherの設定で利用者が割り当てる形になる。

- Custom Query Hotkeysに `no `（末尾スペース付き）を登録し、推奨キー `Ctrl+Alt+N`
  を割り当てると、どのアプリを使っていてもこのキーで投稿入力を開ける

推奨キーが他のアプリやコマンドと衝突する場合は、別の組み合わせに変えてよい。

## 鍵の置き場所

秘密鍵（`nsec1...` または64桁hex）は設定パネルから登録する。
鍵は Windows 資格情報マネージャー（Credential Manager）に保存され、ファイルには書かれない。
投稿専用CLIの [nos](https://github.com/PlebOne/nos) と同じ置き場所で、
コマンドパレット版と共用する（対象名 `NostrPostCmdPal/nsec`）。
Flow Launcherの設定JSONには鍵を入れない。

注意: 資格情報マネージャーに保存した鍵は、同じ Windows ユーザーで動く他プロセスからも読める。
鍵をPCに置く方式の割り切り。気になる場合はリモート署名（NIP-46）方式のクライアントを使うこと。

鍵の切り替えと削除も設定パネルから行える。
切り替えは別の秘密鍵（nsec）を貼り付けて上書き保存する形で、複数アカウントは保持しない。
削除は確認ダイアログのあと、Windows資格情報マネージャーから消す。
手動で消す場合は、Windows の「資格情報マネージャー」から `NostrPostCmdPal/nsec` を削除するか、
PowerShellで `cmdkey /delete:NostrPostCmdPal/nsec` を実行する。
プラグインをアンインストールしても鍵とリレー設定ファイルは残るため、消したい場合は上記の方法で消すこと。

## 使い方

1. Flow Launcherを開く（既定は Alt+Space）
2. `no 本文` と打つ（本文の候補と文字数が出る）
3. Enterで投稿する。結果は通知で「投稿しました (n/m リレー)」と出る

投稿先リレーは設定パネルで1行1件で変更できる。既定は
eHagaki/Rabbit合わせ（実機でRabbit日本語TLへの表示を確認した4件）の
`wss://nos.lol`, `wss://relay-jp.nostr.wirednet.jp`, `wss://yabu.me`, `wss://r.kojira.io`。

リレー設定の正本は、ユーザープロファイル直下の設定ファイル
`nostr-post-cmdpal.relays.txt`（1行に1リレー、`#` で始まる行はコメント。
コマンドパレット版と共用）。無ければ既定値で自動作成される。
設定パネルで保存するとこのファイルへ書き戻され、ファイルを手動で書き換えた場合は
次に設定パネルを開いたときと投稿時に反映される。既に設定ファイルがある環境では、
既定値の変更は自動では反映されない。その場合は設定ファイルを手で書き換えること。

## ビルド

アイコン生成後に `dotnet build -c Release` する（.NET 9 / Windows）。

```powershell
python scripts/generate-assets.py
dotnet build Flow.Launcher.Plugin.NostrPost -c Release
```

アイコン原画は透過PNGで、`Flow.Launcher.Plugin.NostrPost/Images/icon.png.b64`
（base64テキスト）として保持している。`scripts/generate-assets.py` が
`Images/icon.png` へ復元する（生成物はリポジトリに入れない）。

出力フォルダ（`plugin.json`、DLL、依存DLL、`Images/icon.png`）をzipに固めると
配布物になる。依存の Secp256k1.Net のネイティブDLLも同梱すること。

## 未検証事項

- 実機でのビルド・読み込み・投稿確認はまだ
- Custom Query Hotkeysで `no ` 入力済み起動ができるかは実機確認が要る
- プラグインストア掲載時の審査（秘密鍵を扱うプラグインへの追加確認の有無）は未確認

## 依存

- Flow.Launcher.Plugin（Flow LauncherプラグインSDK）
- Secp256k1.Net（BIP-340 Schnorr署名）

## 謝辞

作るにあたって、以下のプロジェクトを参考にさせてもらった。ありがとうございます。

- [eHagaki](https://github.com/Lokuyow/ehagaki): 投稿処理、既定リレー、文字数まわり、clientタグの考え方
- [Rabbit](https://syusui-s.github.io/rabbit/): 日本語タイムラインへの表示確認
- [nos](https://github.com/PlebOne/nos): 鍵をWindows資格情報マネージャーへ保存する方式
- [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher) と
  [EverythingCommandPalette](https://github.com/lin-ycv/EverythingCommandPalette) など、
  ランチャー拡張の実例: 拡張機能の構成や配布方法

## ライセンス

MIT License。詳細は [LICENSE](LICENSE) を参照。
