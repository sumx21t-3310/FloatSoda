using FloatSoda.OVR.Exceptions;

namespace FloatSoda.OVR.Overlay;

/// <summary>オーバーレイの SteamVR 上の識別情報とネイティブハンドルを所有します。</summary>
public interface IOverlayIdentity : IDisposable
{
    /// <summary>SteamVR 上でオーバーレイを識別するための、変わらないキーを取得します。</summary>
    string Key { get; }

    /// <summary>ユーザーに表示されるオーバーレイ名を取得します。</summary>
    string Name { get; }

    /// <summary>OpenVR のネイティブオーバーレイハンドルを取得します。</summary>
    ulong Handle { get; }
}

/// <summary>通常の OpenVR オーバーレイの識別情報を新規作成するか、既存のものを引き継ぎます。</summary>
public class OverlayIdentity : IOverlayIdentity
{
    private ulong _handle;

    /// <inheritdoc />
    public string Key { get; protected init; }

    /// <inheritdoc />
    public string Name { get; protected init; }

    /// <inheritdoc />
    public ulong Handle
    {
        get => _handle;
        private set => _handle = value;
    }

    /// <summary>オーバーレイの識別情報を新規作成するか、既存のハンドルを引き継ぎます。</summary>
    /// <param name="key">SteamVR 上でオーバーレイを識別するための、変わらないキー。</param>
    /// <param name="name">ユーザーに表示されるオーバーレイ名。</param>
    /// <param name="overlayHandle">引き継ぐ既存のハンドル。無効なハンドルを指定すると、新しいオーバーレイを作成します。</param>
    public OverlayIdentity(
        string key,
        string name,
        ulong overlayHandle = OpenVR.k_ulOverlayHandleInvalid
    )
    {
        Key = key;
        Name = name;
        _handle = overlayHandle;

        if (_handle == OpenVR.k_ulOverlayHandleInvalid)
        {
            OpenVR.Overlay.CreateOverlay(Key, Name, ref _handle).ThrowIfError();
        }
    }

    /// <summary>所有する OpenVR オーバーレイがまだ破棄されていない場合に破棄します。</summary>
    public virtual void Dispose()
    {
        if (Handle != OpenVR.k_ulOverlayHandleInvalid)
        {
            OpenVR.Overlay.DestroyOverlay(Handle).ThrowIfError();
            Handle = OpenVR.k_ulOverlayHandleInvalid;
        }
    }
}

/// <summary>SteamVR ダッシュボードオーバーレイの本体とサムネイルのハンドルを所有します。</summary>
public class DashboardOverlayIdentity : IOverlayIdentity
{
    /// <inheritdoc />
    public string Key { get; init; }

    /// <inheritdoc />
    public string Name { get; init; }

    /// <inheritdoc />
    public ulong Handle { get; private set; }

    /// <summary>ダッシュボードのサムネイルのネイティブハンドルを取得します。</summary>
    public ulong ThumbnailHandle { get; private set; }

    /// <summary>ダッシュボードオーバーレイとそのサムネイルを作成します。</summary>
    /// <param name="key">SteamVR 上でオーバーレイを識別するための、変わらないキー。</param>
    /// <param name="name">ユーザーに表示されるダッシュボード名。</param>
    public DashboardOverlayIdentity(string key, string name)
    {
        Key = key;
        Name = name;

        ulong mainHandle = OpenVR.k_ulOverlayHandleInvalid;
        ulong thumbHandle = OpenVR.k_ulOverlayHandleInvalid;

        OpenVR
            .Overlay.CreateDashboardOverlay(Key, Name, ref mainHandle, ref thumbHandle)
            .ThrowIfError();

        Handle = mainHandle;
        ThumbnailHandle = thumbHandle;
    }

    /// <summary>ダッシュボードオーバーレイがまだ破棄されていない場合に破棄します。</summary>
    public void Dispose()
    {
        if (Handle != OpenVR.k_ulOverlayHandleInvalid)
        {
            OpenVR.Overlay.DestroyOverlay(Handle).ThrowIfError();
            Handle = OpenVR.k_ulOverlayHandleInvalid;
        }
    }
}
