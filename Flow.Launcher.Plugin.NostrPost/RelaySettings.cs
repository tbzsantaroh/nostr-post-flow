using System.IO;
using NostrPost.Nostr;

namespace Flow.Launcher.Plugin.NostrPost;

// 投稿先リレーの設定。
// 正本はユーザープロファイル直下の設定ファイル nostr-post-cmdpal.relays.txt
// （1行1リレー。コマンドパレット版と共用する）。
// 設定パネルはそのファイルの編集画面で、保存するとファイルへ書き戻す。
// ファイルを手動で書き換えた場合は、次に設定パネルを開いたときと投稿時に反映される。
// ファイルが無ければ既定値で作成する。
internal static class RelaySettings
{
    public static readonly string RelayFilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "nostr-post-cmdpal.relays.txt");

    // 投稿時に使うリレー。毎回ファイルを読むので手動編集がすぐ効く
    public static string[] Relays => LoadRelays();

    public static string[] LoadRelays()
    {
        try
        {
            if (!File.Exists(RelayFilePath))
            {
                SaveRelays(NostrPoster.DefaultRelays);
                return NostrPoster.DefaultRelays;
            }

            var relays = File.ReadAllLines(RelayFilePath)
                .Select(line => line.Trim())
                .Where(line => line.Length > 0 && !line.StartsWith('#'))
                .ToArray();
            return relays.Length > 0 ? relays : NostrPoster.DefaultRelays;
        }
        catch (Exception)
        {
            return NostrPoster.DefaultRelays;
        }
    }

    public static void SaveRelays(string[] relays)
    {
        try
        {
            var lines = new[]
            {
                "# no (Nostr一行投稿) 投稿先リレー。1行に1つ、wss:// から始まるURLを書く。",
                "# Flow Launcher版の設定パネルで保存するとこのファイルも書き換わる。",
            }.Concat(relays);
            File.WriteAllLines(RelayFilePath, lines);
        }
        catch (Exception)
        {
        }
    }

    public static string[] SplitRelays(string? value) =>
        (value ?? string.Empty)
            .Split([',', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
