using System.Text.RegularExpressions;
using FloatSoda.OVR.Exceptions;

namespace FloatSoda.OVR;

/// <summary>OpenVR に要求する機能と起動時の動作を指定します。</summary>
public enum ApplicationType
{
    /// <summary>
    /// 3D 環境を描画するアプリケーションです。
    /// </summary>
    Scene = EVRApplicationType.VRApplication_Scene,

    /// <summary>
    /// オーバーレイまたはダッシュボードだけを操作するアプリケーションです。
    /// </summary>
    Overlay = EVRApplicationType.VRApplication_Overlay,

    /// <summary>
    /// SteamVR を起動しないアプリケーションです。SteamVR が起動していない場合、
    /// VR_Init の呼び出しは <see cref="EVRInitError.Init_NoServerForBackgroundApp"/> で失敗します。
    /// </summary>
    Background = EVRApplicationType.VRApplication_Background,

    /// <summary>
    /// ハードウェアが接続されていなくても起動するアプリケーションです。動作が保証されるのは、
    /// IVRSettings と IVRApplications のインターフェースだけです。
    /// インストーラーなどに適しています。
    /// </summary>
    Utility = EVRApplicationType.VRApplication_Utility,

    /// <summary>OpenVR のほかの種別に当てはまらないアプリケーションです。</summary>
    Other = EVRApplicationType.VRApplication_Other,
}

/// <summary>
/// SteamVR のアプリケーションキーです。使用できる文字は、ASCII の小文字、数字、ドット、
/// アンダースコアです。長さは127文字以内です。OpenVR の
/// <c>k_unMaxApplicationKeyLength</c> は、終端の null 文字を含めて128です。
/// </summary>
public readonly record struct AppKey(string Value)
{
    /// <summary>アプリケーションキーの文字列を取得します。</summary>
    /// <exception cref="ArgumentOutOfRangeException"><c>init</c> アクセサーに渡した値が127文字を超える場合。</exception>
    /// <exception cref="FormatException"><c>init</c> アクセサーに渡した値が空、または使用できない文字を含む場合。</exception>
    public string Value
    {
        get;
        init
        {
            if (value.Length > 127)
                throw new ArgumentOutOfRangeException(nameof(value));
            if (!Regex.IsMatch(value, "^[a-z0-9_.]+$"))
                throw new FormatException();

            field = value;
        }
    } = Value;

    /// <summary>アプリケーションキーの文字列を返します。</summary>
    public override string ToString() => Value;

    /// <summary>アプリケーションキーを文字列に変換します。</summary>
    /// <param name="key">変換するアプリケーションキー。</param>
    public static implicit operator string(AppKey key) => key.Value;
}

/// <summary>アプリケーションの初期化に使う識別情報と OpenVR のアプリケーション種別を表します。</summary>
/// <param name="Key">SteamVR に登録されたアプリケーションキー。</param>
/// <param name="Type">OpenVR に要求する機能と起動時の動作。</param>
public record OVRAppInfo(AppKey Key, ApplicationType Type = ApplicationType.Overlay)
{
    /// <summary>OpenVR に渡す起動情報を取得します。現在は常に空文字列です。</summary>
    public string StartupInfo => "";
}

/// <summary>初期化済みの OpenVR アプリケーションコンテキストを所有します。</summary>
/// <remarks>プロセス全体で共有されるコンテキストを、すべての OpenVR オブジェクトが使い終えてから破棄してください。</remarks>
public class OVRApplication : IDisposable
{
    /// <summary>初期化済みの OpenVR システムインターフェースを取得します。</summary>
    public CVRSystem OVRSystem { get; init; }

    /// <summary>初期化に使用したアプリケーション情報を取得します。</summary>
    public OVRAppInfo Info { get; init; }

    /// <summary>
    /// <see cref="OVRApplication"/> の新しいインスタンスを作成し、初期化します。
    /// <paramref name="appInfo"/> を使用して、プロセス全体で共有される OpenVR API を初期化します。
    /// </summary>
    /// <param name="appInfo">OpenVR の初期化に使うアプリケーションの識別情報と種別。</param>
    /// <exception cref="VRInitializeException">OpenVR の初期化に失敗した場合。</exception>
    public OVRApplication(OVRAppInfo appInfo)
    {
        Info = appInfo;
        // Attempt to initialize a new OpenVR context
        var err = EVRInitError.None;
        OVRSystem = OpenVR.Init(ref err, (EVRApplicationType)Info.Type, Info.StartupInfo);

        err.ThrowIfError();
    }

    /// <summary>SteamVR がこのアプリケーションを自動起動するかどうかを取得または設定します。</summary>
    public bool AutoLaunch
    {
        get => OpenVR.Applications.GetApplicationAutoLaunch(Info.Key);
        set => OpenVR.Applications.SetApplicationAutoLaunch(Info.Key, value).ThrowIfError();
    }

    /// <summary>アプリケーションキーが現在 SteamVR に登録されているかどうかを取得します。</summary>
    public bool Installed => OpenVR.Applications.IsApplicationInstalled(Info.Key);

    /// <summary>
    /// このプロセスを、<see cref="Info"/> のアプリケーションキーで SteamVR に登録します。
    /// </summary>
    /// <remarks>
    /// <see cref="OpenVR.Init"/> は OpenVR API を初期化するだけで、呼び出し元のプロセスを
    /// マニフェストの <c>app_key</c> に関連付けません。起動時に1回、このメソッドを呼び出してください。
    /// <see cref="AutoLaunch"/> とシーン遷移が正しく動作するには、プロセスと AppKey の関連付けが必要です。
    /// <see cref="Info"/> のキーは、事前に SteamVR へ登録しておく必要があります
    /// (<see cref="OVRApplications.AddManifest"/> と <see cref="Installed"/> を参照)。
    /// 登録されていない場合は、<see cref="EVRApplicationError.UnknownApplication"/> を持つ
    /// <see cref="Exceptions.VRApplicationException"/> をスローします。
    /// </remarks>
    /// <exception cref="Exceptions.VRApplicationException">アプリケーションキーが SteamVR に登録されていない場合、または OpenVR のほかのアプリケーションエラーが発生した場合。</exception>
    public void Identify() =>
        OpenVR
            .Applications.IdentifyApplication((uint)Environment.ProcessId, Info.Key)
            .ThrowIfError();

    /// <summary>プロセス全体で共有される OpenVR コンテキストを終了します。</summary>
    public void Dispose()
    {
        OpenVR.Shutdown();
        GC.SuppressFinalize(this);
    }

    /// <summary>明示的に破棄されなかった場合に、OpenVR コンテキストを解放します。</summary>
    ~OVRApplication() => Dispose();
}

/// <summary>
/// SteamVR のアプリケーション登録全体を対象とする、状態を持たない操作を提供します。
/// 呼び出し元プロセス自身の <see cref="OVRApplication"/> の識別情報は対象にしません。
/// 事前に(<see cref="OVRApplication"/> を通じて)<see cref="OpenVR.Init"/> を呼び出しておく必要があります。
/// </summary>
public static class OVRApplications
{
    /// <summary>指定した <paramref name="appKey"/> で登録されているアプリケーションを起動します。</summary>
    /// <param name="appKey">SteamVR に登録されたアプリケーションキー。</param>
    public static void Launch(string appKey) =>
        OpenVR.Applications.LaunchApplication(appKey).ThrowIfError();

    /// <summary>アプリケーションマニフェストを SteamVR に追加します。</summary>
    /// <param name="path">マニフェストファイルの絶対パス。</param>
    /// <param name="temporal">登録を現在の SteamVR セッションの間だけ有効にする場合は <see langword="true"/>。</param>
    public static void AddManifest(string path, bool temporal = false)
    {
        OpenVR.Applications.AddApplicationManifest(path, temporal).ThrowIfError();
    }

    /// <summary>アプリケーションマニフェストを SteamVR から削除します。</summary>
    /// <param name="path">マニフェストファイルの絶対パス。</param>
    public static void RemoveApplicationManifest(string path)
    {
        OpenVR.Applications.RemoveApplicationManifest(path).ThrowIfError();
    }

    /// <summary>登録されたアプリケーションを SteamVR が起動できるかどうかを確認します。</summary>
    /// <param name="appKey">SteamVR に登録されたアプリケーションキー。</param>
    public static void PerformPreLaunchCheck(string appKey)
    {
        OpenVR.Applications.PerformApplicationPrelaunchCheck(appKey).ThrowIfError();
    }
}
