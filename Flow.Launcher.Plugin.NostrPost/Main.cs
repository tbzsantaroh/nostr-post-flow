using System.Globalization;
using System.Windows.Controls;
using NostrPost.Nostr;

namespace Flow.Launcher.Plugin.NostrPost;

// Flow Launcherから、文章を一行打って Nostr (kind 1) へ投稿するだけのプラグイン。
// キーワードは "no"。`no 本文` と打ってEnterで投稿し、結果を通知する。
public class Main : IPlugin, ISettingProvider, IPluginI18n
{
    private PluginInitContext? _context;

    public void Init(PluginInitContext context)
    {
        _context = context;
    }

    public List<Result> Query(Query query)
    {
        var content = PostContent.Normalize(query.Search);

        if (!CredentialStore.HasSecretKey())
        {
            return
            [
                new Result
                {
                    Title = Strings.T("key_not_registered"),
                    SubTitle = Strings.T("key_not_registered_hint"),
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
                    Title = content.Text.Length > 0 ? PostContent.TitleFor(content.Text) : "no",
                    SubTitle = content.Error,
                    IcoPath = "Images\\icon.png",
                    Score = Result.MaxScore,
                    Action = _ =>
                    {
                        _context?.API.ShowMsg(Strings.T("cannot_post"), content.Error ?? string.Empty, "Images\\icon.png");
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
                SubTitle = string.Format(Strings.T("enter_to_post"), content.Length),
                IcoPath = "Images\\icon.png",
                Score = Result.MaxScore,
                Action = unused =>
                {
                    // 投稿は裏で進め、検索ウィンドウはすぐ閉じる。
                    // 全リレーの応答（最大8秒のタイムアウト）を待つと体感が遅いため。
                    // 投稿開始も少し遅らせ、ウィンドウが消える動作と競合させない。
                    var text = content.Text;
                    _ = Task.Run(async () =>
                    {
                        await Task.Delay(300);
                        await PostLatestAsync(text);
                    });
                    return true;
                },
            },
        ];
    }

    private async Task PostLatestAsync(string text)
    {
        var content = PostContent.Normalize(text);
        if (!content.IsValid)
        {
            _context?.API.ShowMsg(Strings.T("cannot_post"), content.Error ?? string.Empty, "Images\\icon.png");
            return;
        }

        var secretKey = CredentialStore.LoadSecretKey();
        if (secretKey is null)
        {
            _context?.API.ShowMsg(
                Strings.T("key_not_registered"),
                Strings.T("key_not_registered_hint_short"),
                "Images\\icon.png");
            return;
        }

        try
        {
            var result = await NostrPoster.PostAsync(secretKey, content.Text, RelaySettings.Relays);
            if (result.Accepted == result.Total)
            {
                // 全リレーへ届いたときは通知しない。
            }
            else if (result.Accepted > 0)
            {
                _context?.API.ShowMsg(
                    string.Format(Strings.T("posted_partial"), result.Accepted, result.Total),
                    string.Join("; ", result.Errors),
                    "Images\\icon.png");
            }
            else
            {
                _context?.API.ShowMsg(
                    Strings.T("post_failed"),
                    string.Join("; ", result.Errors),
                    "Images\\icon.png");
            }
        }
        catch (Exception ex)
        {
            _context?.API.ShowMsg(Strings.T("post_error"), ex.Message, "Images\\icon.png");
        }
        finally
        {
            Array.Clear(secretKey);
        }
    }

    public Control CreateSettingPanel() => new SettingsPanel(_context);

    public string GetTranslatedPluginTitle() => Strings.T("plugin_title");

    public string GetTranslatedPluginDescription() => Strings.T("plugin_description");

    public void OnCultureInfoChanged(CultureInfo newCulture) => Strings.SetCulture(newCulture);
}
