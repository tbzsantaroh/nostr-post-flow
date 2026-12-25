using System.Windows.Controls;
using NostrPost.Nostr;

namespace Flow.Launcher.Plugin.NostrPost;

// Flow Launcherから、文章を一行打って Nostr (kind 1) へ投稿するだけのプラグイン。
// キーワードは "no"。`no 本文` と打ってEnterで投稿し、結果を通知する。
public class Main : IPlugin, ISettingProvider
{
    private PluginInitContext? _context;

    // Queryがキー入力ごとに呼ばれ、ResultのActionが古い本文を掴むことがあるため、
    // 最新の本文をここに保持してAction側で読む。
    private string _latestText = string.Empty;

    public void Init(PluginInitContext context)
    {
        _context = context;
    }

    public List<Result> Query(Query query)
    {
        var content = PostContent.Normalize(query.Search);
        _latestText = content.Text;

        if (!CredentialStore.HasSecretKey())
        {
            return
            [
                new Result
                {
                    Title = "秘密鍵が未登録です",
                    SubTitle = "Flow Launcherの設定 → プラグイン → no から秘密鍵（nsec）を登録してください",
                    IcoPath = "Images\\icon.png",
                    Score = Result.MaxScore,
                    Action = _ => false,
                },
            ];
        }

        if (!content.IsValid)
        {
            return
            [
                new Result
                {
                    Title = content.Text.Length > 0 ? PostContent.TitleFor(content.Text) : "no — Nostr一行投稿",
                    SubTitle = content.Error,
                    IcoPath = "Images\\icon.png",
                    Score = Result.MaxScore,
                    Action = _ =>
                    {
                        _context?.API.ShowMsg("投稿できません", content.Error ?? string.Empty, "Images\\icon.png");
                        return false;
                    },
                },
            ];
        }

        return
        [
            new Result
            {
                Title = PostContent.TitleFor(content.Text),
                SubTitle = $"EnterでNostrへ投稿（{content.Length:N0}文字）",
                IcoPath = "Images\\icon.png",
                Score = Result.MaxScore,
                AsyncAction = async _ =>
                {
                    await PostLatestAsync();
                    return true; // 検索ウィンドウを閉じる
                },
            },
        ];
    }

    private async Task PostLatestAsync()
    {
        var content = PostContent.Normalize(_latestText);
        if (!content.IsValid)
        {
            _context?.API.ShowMsg("投稿できません", content.Error ?? string.Empty, "Images\\icon.png");
            return;
        }

        var secretKey = CredentialStore.LoadSecretKey();
        if (secretKey is null)
        {
            _context?.API.ShowMsg(
                "秘密鍵が未登録です",
                "Flow Launcherの設定 → プラグイン → no から登録してください",
                "Images\\icon.png");
            return;
        }

        try
        {
            var result = await NostrPoster.PostAsync(secretKey, content.Text, RelaySettings.Relays);
            if (result.Accepted > 0)
            {
                _context?.API.ShowMsg(
                    $"投稿しました ({result.Accepted}/{result.Total} リレー)",
                    string.Empty,
                    "Images\\icon.png");
            }
            else
            {
                _context?.API.ShowMsg(
                    "投稿に失敗しました",
                    string.Join("; ", result.Errors),
                    "Images\\icon.png");
            }
        }
        catch (Exception ex)
        {
            _context?.API.ShowMsg("投稿エラー", ex.Message, "Images\\icon.png");
        }
        finally
        {
            Array.Clear(secretKey);
        }
    }

    public Control CreateSettingPanel() => new SettingsPanel(_context);
}
