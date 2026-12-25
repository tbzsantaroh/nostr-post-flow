using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NostrPost.Nostr;

namespace Flow.Launcher.Plugin.NostrPost;

// 設定パネル。秘密鍵の登録・切り替え・削除と、投稿先リレーの編集。
// 秘密鍵はWindows資格情報マネージャーに保存し、Flow Launcherの設定JSONには入れない。
// 入力欄はPasswordBoxなので、入力中は伏せ字になる。
internal sealed class SettingsPanel : UserControl
{
    private readonly PluginInitContext? _context;
    private readonly PasswordBox _keyBox = new();
    private readonly TextBox _relaysBox = new()
    {
        AcceptsReturn = true,
        TextWrapping = TextWrapping.NoWrap,
        MinLines = 4,
    };
    private readonly TextBlock _status = new() { TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock _keyBadge = new()
    {
        FontWeight = FontWeights.Bold,
        Margin = new Thickness(8, 0, 0, 0),
    };

    // 登録済み表示用のダミー。本物の鍵は入力欄に残さない。
    private const string RegisteredPlaceholder = "●●●●●●●●●●●●";
    private bool _showingPlaceholder;

    public SettingsPanel(PluginInitContext? context)
    {
        _context = context;

        var panel = new StackPanel { Margin = new Thickness(12) };

        var keyHeader = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(0, 0, 0, 4),
        };
        keyHeader.Children.Add(new TextBlock
        {
            Text = "秘密鍵（nsec1... または64桁hex）",
            FontWeight = FontWeights.Bold,
        });
        keyHeader.Children.Add(_keyBadge);
        panel.Children.Add(keyHeader);
        panel.Children.Add(new TextBlock
        {
            Text = "Windows資格情報マネージャーに保存します。ファイルには書きません。"
                   + "別の鍵を貼り付けて保存すると切り替わります（複数アカウントは保持しません）。",
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 4),
        });
        if (CredentialStore.HasSecretKey())
        {
            ShowPlaceholder();
        }

        // ダミー表示のまま入力を始めたら、貼り付け・入力で置き換わるよう全選択する。
        _keyBox.GotKeyboardFocus += (_, _) =>
        {
            if (_showingPlaceholder)
            {
                _keyBox.SelectAll();
            }
        };
        _keyBox.PasswordChanged += (_, _) =>
        {
            if (_showingPlaceholder && _keyBox.Password != RegisteredPlaceholder)
            {
                _showingPlaceholder = false;
            }
        };
        panel.Children.Add(_keyBox);

        var keyButtons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(0, 6, 0, 12),
        };
        var saveKey = new Button { Content = "秘密鍵を保存／切り替え", Padding = new Thickness(8, 2, 8, 2) };
        saveKey.Click += (_, _) => SaveKey();
        var deleteKey = new Button
        {
            Content = "保存した秘密鍵を削除",
            Padding = new Thickness(8, 2, 8, 2),
            Margin = new Thickness(8, 0, 0, 0),
        };
        deleteKey.Click += (_, _) => DeleteKey();
        keyButtons.Children.Add(saveKey);
        keyButtons.Children.Add(deleteKey);
        panel.Children.Add(keyButtons);

        panel.Children.Add(new TextBlock
        {
            Text = "投稿先リレー（1行に1つ）",
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 0, 0, 4),
        });
        panel.Children.Add(new TextBlock
        {
            Text = $"設定ファイルは {RelaySettings.RelayFilePath} です。ここで保存するとファイルへ書き戻します。",
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 4),
        });
        _relaysBox.Text = string.Join(Environment.NewLine, RelaySettings.LoadRelays());
        panel.Children.Add(_relaysBox);

        var saveRelays = new Button
        {
            Content = "リレーを保存",
            Padding = new Thickness(8, 2, 8, 2),
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 6, 0, 12),
        };
        saveRelays.Click += (_, _) => SaveRelays();
        panel.Children.Add(saveRelays);

        panel.Children.Add(_status);
        Content = panel;
        UpdateStatus();
    }

    private void ShowPlaceholder()
    {
        _showingPlaceholder = true;
        _keyBox.Password = RegisteredPlaceholder;
    }

    private void SaveKey()
    {
        if (_showingPlaceholder)
        {
            SetStatus("秘密鍵は登録済みです。切り替える場合は別の鍵を貼り付けてください。");
            return;
        }

        var secretKey = Bech32.ParseSecretKey(_keyBox.Password);
        if (secretKey is null)
        {
            SetStatus("秘密鍵の形式が正しくありません（nsec1... または64桁hex）。");
            return;
        }

        try
        {
            var replacing = CredentialStore.HasSecretKey();
            var saved = CredentialStore.SaveSecretKey(secretKey);
            if (saved)
            {
                ShowPlaceholder();
            }

            UpdateKeyBadge();
            SetStatus(saved
                ? replacing ? "秘密鍵を切り替えました。" : "秘密鍵を登録しました。"
                : replacing ? "切り替えに失敗しました。" : "登録に失敗しました。");
        }
        finally
        {
            Array.Clear(secretKey);
        }
    }

    private void DeleteKey()
    {
        if (!CredentialStore.HasSecretKey())
        {
            SetStatus("保存された秘密鍵はありません。");
            return;
        }

        var answer = MessageBox.Show(
            "Windows資格情報マネージャーから秘密鍵を削除しますか？"
            + "削除後は投稿できなくなり、再び使うには登録し直しが必要です。",
            "保存した秘密鍵を削除",
            MessageBoxButton.OKCancel,
            MessageBoxImage.Warning);
        if (answer != MessageBoxResult.OK)
        {
            return;
        }

        var deleted = CredentialStore.DeleteSecretKey();
        if (deleted)
        {
            _showingPlaceholder = false;
            _keyBox.Clear();
        }

        UpdateKeyBadge();
        SetStatus(deleted
            ? "秘密鍵を削除しました。"
            : "秘密鍵の削除に失敗しました。");
    }

    private void SaveRelays()
    {
        var relays = RelaySettings.SplitRelays(_relaysBox.Text);
        if (relays.Length == 0)
        {
            SetStatus("リレーが空です。wss:// から始まるURLを1行に1つ書いてください。");
            return;
        }

        RelaySettings.SaveRelays(relays);
        _relaysBox.Text = string.Join(Environment.NewLine, RelaySettings.LoadRelays());
        SetStatus("リレーを保存しました。");
    }

    private void UpdateStatus()
    {
        UpdateKeyBadge();
        SetStatus(CredentialStore.HasSecretKey()
            ? "秘密鍵は登録済みです。"
            : "秘密鍵は未登録です。");
    }

    private void UpdateKeyBadge()
    {
        var registered = CredentialStore.HasSecretKey();
        _keyBadge.Text = registered ? "✓ 登録済み" : "○ 未登録";
        _keyBadge.Foreground = registered
            ? new SolidColorBrush(Color.FromRgb(0x43, 0xA0, 0x47))
            : Brushes.Gray;
    }

    private void SetStatus(string message)
    {
        _status.Text = message;
    }
}
