using System.Globalization;

namespace Flow.Launcher.Plugin.NostrPost;

// 表示文言の日英切り替え。Flow Launcherの言語設定（OnCultureInfoChanged）に追従し、
// 日本語以外は英語で表示する。
internal static class Strings
{
    private static bool _japanese = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ja";

    public static void SetCulture(CultureInfo culture)
    {
        _japanese = culture.TwoLetterISOLanguageName == "ja";
    }

    public static string T(string key) =>
        (_japanese ? Japanese : English).TryGetValue(key, out var text) ? text : key;

    private static readonly Dictionary<string, string> Japanese = new()
    {
        ["plugin_title"] = "no",
        ["plugin_description"] = "Nostrへ文章を一行だけ投稿する",
        ["key_not_registered"] = "秘密鍵が未登録です",
        ["key_not_registered_hint"] = "Flow Launcherの設定 → プラグイン → no から秘密鍵（nsec）を登録してください",
        ["key_not_registered_hint_short"] = "Flow Launcherの設定 → プラグイン → no から登録してください",
        ["cannot_post"] = "投稿できません",
        ["enter_to_post"] = "EnterでNostrへ投稿（{0:N0}文字）",
        ["posted_partial"] = "投稿しました ({0}/{1} リレー)",
        ["post_failed"] = "投稿に失敗しました",
        ["post_error"] = "投稿エラー",
        ["enter_one_line"] = "投稿する一行を入力してください",
        ["too_long"] = "長すぎます（{0:N0}文字）。上限は{1:N0}文字です",
        ["secret_key_label"] = "秘密鍵（nsec1... または64桁hex）",
        ["secret_key_note"] = "Windows資格情報マネージャーに保存します。ファイルには書きません。"
            + "別の鍵を貼り付けて保存すると切り替わります（複数アカウントは保持しません）。",
        ["save_replace_key"] = "秘密鍵を保存／切り替え",
        ["delete_saved_key"] = "保存した秘密鍵を削除",
        ["relays_label"] = "投稿先リレー（1行に1つ）",
        ["relays_file_note"] = "設定ファイルは {0} です。ここで保存するとファイルへ書き戻します。",
        ["save_relays"] = "リレーを保存",
        ["key_already_registered"] = "秘密鍵は登録済みです。切り替える場合は別の鍵を貼り付けてください。",
        ["key_invalid_format"] = "秘密鍵の形式が正しくありません（nsec1... または64桁hex）。",
        ["key_replaced"] = "秘密鍵を切り替えました。",
        ["key_registered"] = "秘密鍵を登録しました。",
        ["key_replace_failed"] = "切り替えに失敗しました。",
        ["key_register_failed"] = "登録に失敗しました。",
        ["no_saved_key"] = "保存された秘密鍵はありません。",
        ["delete_key_confirm"] = "Windows資格情報マネージャーから秘密鍵を削除しますか？"
            + "削除後は投稿できなくなり、再び使うには登録し直しが必要です。",
        ["key_deleted"] = "秘密鍵を削除しました。",
        ["key_delete_failed"] = "秘密鍵の削除に失敗しました。",
        ["relays_empty"] = "リレーが空です。wss:// から始まるURLを1行に1つ書いてください。",
        ["relays_saved"] = "リレーを保存しました。",
        ["key_is_registered"] = "秘密鍵は登録済みです。",
        ["key_is_not_registered"] = "秘密鍵は未登録です。",
        ["badge_registered"] = "✓ 登録済み",
        ["badge_not_registered"] = "○ 未登録",
    };

    private static readonly Dictionary<string, string> English = new()
    {
        ["plugin_title"] = "no",
        ["plugin_description"] = "Post a single line of text to Nostr",
        ["key_not_registered"] = "Secret key not registered",
        ["key_not_registered_hint"] = "Register your secret key (nsec) in Flow Launcher Settings → Plugins → no",
        ["key_not_registered_hint_short"] = "Register it in Flow Launcher Settings → Plugins → no",
        ["cannot_post"] = "Cannot post",
        ["enter_to_post"] = "Press Enter to post to Nostr ({0:N0} characters)",
        ["posted_partial"] = "Posted ({0}/{1} relays)",
        ["post_failed"] = "Failed to post",
        ["post_error"] = "Post error",
        ["enter_one_line"] = "Type the line you want to post",
        ["too_long"] = "Too long ({0:N0} characters). The limit is {1:N0} characters",
        ["secret_key_label"] = "Secret key (nsec1... or 64-digit hex)",
        ["secret_key_note"] = "Stored in the Windows Credential Manager, never in a file. "
            + "Paste a different key and save to replace it (only one account is kept).",
        ["save_replace_key"] = "Save / replace secret key",
        ["delete_saved_key"] = "Delete saved secret key",
        ["relays_label"] = "Relays to post to (one per line)",
        ["relays_file_note"] = "The settings file is {0}. Saving here writes back to that file.",
        ["save_relays"] = "Save relays",
        ["key_already_registered"] = "A secret key is already registered. Paste a different key to replace it.",
        ["key_invalid_format"] = "Invalid secret key format (nsec1... or 64-digit hex).",
        ["key_replaced"] = "Secret key replaced.",
        ["key_registered"] = "Secret key registered.",
        ["key_replace_failed"] = "Failed to replace the secret key.",
        ["key_register_failed"] = "Failed to register the secret key.",
        ["no_saved_key"] = "No saved secret key.",
        ["delete_key_confirm"] = "Delete the secret key from the Windows Credential Manager? "
            + "You will not be able to post until you register a key again.",
        ["key_deleted"] = "Secret key deleted.",
        ["key_delete_failed"] = "Failed to delete the secret key.",
        ["relays_empty"] = "No relays. Write one URL starting with wss:// per line.",
        ["relays_saved"] = "Relays saved.",
        ["key_is_registered"] = "Secret key is registered.",
        ["key_is_not_registered"] = "Secret key is not registered.",
        ["badge_registered"] = "✓ Registered",
        ["badge_not_registered"] = "○ Not registered",
    };
}
