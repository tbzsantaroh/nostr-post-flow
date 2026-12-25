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
            Text = Strings.T("secret_key_label"),
            FontWeight = FontWeights.Bold,
        });
        keyHeader.Children.Add(_keyBadge);
        panel.Children.Add(keyHeader);
        panel.Children.Add(new TextBlock
        {
            Text = Strings.T("secret_key_note"),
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
        var saveKey = new Button { Content = Strings.T("save_replace_key"), Padding = new Thickness(8, 2, 8, 2) };
        saveKey.Click += (_, _) => SaveKey();
        var deleteKey = new Button
        {
            Content = Strings.T("delete_saved_key"),
            Padding = new Thickness(8, 2, 8, 2),
            Margin = new Thickness(8, 0, 0, 0),
        };
        deleteKey.Click += (_, _) => DeleteKey();
        keyButtons.Children.Add(saveKey);
        keyButtons.Children.Add(deleteKey);
        panel.Children.Add(keyButtons);

        panel.Children.Add(new TextBlock
        {
            Text = Strings.T("relays_label"),
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 0, 0, 4),
        });
        panel.Children.Add(new TextBlock
        {
            Text = string.Format(Strings.T("relays_file_note"), RelaySettings.RelayFilePath),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 4),
        });
        _relaysBox.Text = string.Join(Environment.NewLine, RelaySettings.LoadRelays());
        panel.Children.Add(_relaysBox);

        var saveRelays = new Button
        {
            Content = Strings.T("save_relays"),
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
            SetStatus(Strings.T("key_already_registered"));
            return;
        }

        var secretKey = Bech32.ParseSecretKey(_keyBox.Password);
        if (secretKey is null)
        {
            SetStatus(Strings.T("key_invalid_format"));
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
                ? replacing ? Strings.T("key_replaced") : Strings.T("key_registered")
                : replacing ? Strings.T("key_replace_failed") : Strings.T("key_register_failed"));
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
            SetStatus(Strings.T("no_saved_key"));
            return;
        }

        var answer = MessageBox.Show(
            Strings.T("delete_key_confirm"),
            Strings.T("delete_saved_key"),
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
            ? Strings.T("key_deleted")
            : Strings.T("key_delete_failed"));
    }

    private void SaveRelays()
    {
        var relays = RelaySettings.SplitRelays(_relaysBox.Text);
        if (relays.Length == 0)
        {
            SetStatus(Strings.T("relays_empty"));
            return;
        }

        RelaySettings.SaveRelays(relays);
        _relaysBox.Text = string.Join(Environment.NewLine, RelaySettings.LoadRelays());
        SetStatus(Strings.T("relays_saved"));
    }

    private void UpdateStatus()
    {
        UpdateKeyBadge();
        SetStatus(CredentialStore.HasSecretKey()
            ? Strings.T("key_is_registered")
            : Strings.T("key_is_not_registered"));
    }

    private void UpdateKeyBadge()
    {
        var registered = CredentialStore.HasSecretKey();
        _keyBadge.Text = registered ? Strings.T("badge_registered") : Strings.T("badge_not_registered");
        _keyBadge.Foreground = registered
            ? new SolidColorBrush(Color.FromRgb(0x43, 0xA0, 0x47))
            : Brushes.Gray;
    }

    private void SetStatus(string message)
    {
        _status.Text = message;
    }
}
