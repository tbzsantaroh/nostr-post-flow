using System.Runtime.InteropServices;
using System.Text;

namespace NostrPost.Nostr;

// Windows 資格情報マネージャー (Credential Manager) に秘密鍵を保存する。
// nos (PlebOne/nos) が使っているのと同じ置き場所。平文ファイルには書かない。
internal static class CredentialStore
{
    private const string TargetName = "NostrPostCmdPal/nsec";
    private const int CredTypeGeneric = 1;
    private const int CredPersistLocalMachine = 2;

    // Queryはキー入力ごとに呼ばれるため、鍵の有無は短時間キャッシュする。
    private static readonly object CacheLock = new();
    private static bool? _hasSecretKeyCache;
    private static DateTime _hasSecretKeyCacheAt;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct Credential
    {
        public int Flags;
        public int Type;
        public string TargetName;
        public string? Comment;
        public long LastWritten;
        public int CredentialBlobSize;
        public IntPtr CredentialBlob;
        public int Persist;
        public int AttributeCount;
        public IntPtr Attributes;
        public string? TargetAlias;
        public string UserName;
    }

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CredWrite(ref Credential credential, int flags);

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CredRead(string targetName, int type, int flags, out IntPtr credentialPtr);

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CredDelete(string targetName, int type, int flags);

    [DllImport("advapi32.dll")]
    private static extern void CredFree(IntPtr buffer);

    public static bool SaveSecretKey(byte[] secretKey)
    {
        var blob = Marshal.AllocHGlobal(secretKey.Length);
        try
        {
            Marshal.Copy(secretKey, 0, blob, secretKey.Length);
            var credential = new Credential
            {
                Type = CredTypeGeneric,
                TargetName = TargetName,
                CredentialBlobSize = secretKey.Length,
                CredentialBlob = blob,
                Persist = CredPersistLocalMachine,
                UserName = "nostr",
            };
            var saved = CredWrite(ref credential, 0);
            if (saved)
            {
                SetHasSecretKeyCache(true);
            }

            return saved;
        }
        finally
        {
            Marshal.FreeHGlobal(blob);
        }
    }

    public static byte[]? LoadSecretKey()
    {
        if (!CredRead(TargetName, CredTypeGeneric, 0, out var ptr))
        {
            return null;
        }

        try
        {
            var credential = Marshal.PtrToStructure<Credential>(ptr);
            if (credential.CredentialBlobSize != 32)
            {
                return null;
            }

            var key = new byte[32];
            Marshal.Copy(credential.CredentialBlob, key, 0, 32);
            return key;
        }
        finally
        {
            CredFree(ptr);
        }
    }

    public static bool HasSecretKey()
    {
        lock (CacheLock)
        {
            if (_hasSecretKeyCache is { } cached
                && DateTime.UtcNow - _hasSecretKeyCacheAt < TimeSpan.FromSeconds(5))
            {
                return cached;
            }
        }

        var key = LoadSecretKey();
        var has = key is not null;
        if (key is not null)
        {
            Array.Clear(key);
        }

        SetHasSecretKeyCache(has);
        return has;
    }

    public static bool DeleteSecretKey()
    {
        var deleted = CredDelete(TargetName, CredTypeGeneric, 0);
        if (deleted)
        {
            SetHasSecretKeyCache(false);
        }

        return deleted;
    }

    private static void SetHasSecretKeyCache(bool has)
    {
        lock (CacheLock)
        {
            _hasSecretKeyCache = has;
            _hasSecretKeyCacheAt = DateTime.UtcNow;
        }
    }
}
