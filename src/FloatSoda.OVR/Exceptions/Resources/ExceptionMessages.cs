using System.Globalization;
using System.Resources;

namespace FloatSoda.OVR.Exceptions.Resources;

/// <summary>
/// ローカライズされた例外メッセージを、型付きのプロパティとして取得します。
/// 文字列は ExceptionMessages.resx(既定、日本語)と ExceptionMessages.en.resx(英語サテライト)にあり、
/// <see cref="CultureInfo.CurrentUICulture"/> に従って解決します。
/// </summary>
internal static class ExceptionMessages
{
    private static readonly ResourceManager ResourceManager = new(
        "FloatSoda.OVR.Exceptions.Resources.ExceptionMessages",
        typeof(ExceptionMessages).Assembly
    );
    public static string VRInitializeException_Unknown => Get("VRInitializeException_Unknown");
    public static string VRInitializeException_Init_InstallationNotFound =>
        Get("VRInitializeException_Init_InstallationNotFound");
    public static string VRInitializeException_Init_InstallationCorrupt =>
        Get("VRInitializeException_Init_InstallationCorrupt");
    public static string VRInitializeException_Init_VRClientDLLNotFound =>
        Get("VRInitializeException_Init_VRClientDLLNotFound");
    public static string VRInitializeException_Init_FileNotFound =>
        Get("VRInitializeException_Init_FileNotFound");
    public static string VRInitializeException_Init_FactoryNotFound =>
        Get("VRInitializeException_Init_FactoryNotFound");
    public static string VRInitializeException_Init_InterfaceNotFound =>
        Get("VRInitializeException_Init_InterfaceNotFound");
    public static string VRInitializeException_Init_InvalidInterface =>
        Get("VRInitializeException_Init_InvalidInterface");
    public static string VRInitializeException_Init_UserConfigDirectoryInvalid =>
        Get("VRInitializeException_Init_UserConfigDirectoryInvalid");
    public static string VRInitializeException_Init_HmdNotFound =>
        Get("VRInitializeException_Init_HmdNotFound");
    public static string VRInitializeException_Init_NotInitialized =>
        Get("VRInitializeException_Init_NotInitialized");
    public static string VRInitializeException_Init_PathRegistryNotFound =>
        Get("VRInitializeException_Init_PathRegistryNotFound");
    public static string VRInitializeException_Init_NoConfigPath =>
        Get("VRInitializeException_Init_NoConfigPath");
    public static string VRInitializeException_Init_NoLogPath =>
        Get("VRInitializeException_Init_NoLogPath");
    public static string VRInitializeException_Init_PathRegistryNotWritable =>
        Get("VRInitializeException_Init_PathRegistryNotWritable");
    public static string VRInitializeException_Init_AppInfoInitFailed =>
        Get("VRInitializeException_Init_AppInfoInitFailed");
    public static string VRInitializeException_Init_Retry =>
        Get("VRInitializeException_Init_Retry");
    public static string VRInitializeException_Init_InitCanceledByUser =>
        Get("VRInitializeException_Init_InitCanceledByUser");
    public static string VRInitializeException_Init_AnotherAppLaunching =>
        Get("VRInitializeException_Init_AnotherAppLaunching");
    public static string VRInitializeException_Init_SettingsInitFailed =>
        Get("VRInitializeException_Init_SettingsInitFailed");
    public static string VRInitializeException_Init_ShuttingDown =>
        Get("VRInitializeException_Init_ShuttingDown");
    public static string VRInitializeException_Init_TooManyObjects =>
        Get("VRInitializeException_Init_TooManyObjects");
    public static string VRInitializeException_Init_NoServerForBackgroundApp =>
        Get("VRInitializeException_Init_NoServerForBackgroundApp");
    public static string VRInitializeException_Init_NotSupportedWithCompositor =>
        Get("VRInitializeException_Init_NotSupportedWithCompositor");
    public static string VRInitializeException_Init_NotAvailableToUtilityApps =>
        Get("VRInitializeException_Init_NotAvailableToUtilityApps");
    public static string VRInitializeException_Init_Internal =>
        Get("VRInitializeException_Init_Internal");
    public static string VRInitializeException_Init_HmdDriverIdIsNone =>
        Get("VRInitializeException_Init_HmdDriverIdIsNone");
    public static string VRInitializeException_Init_HmdNotFoundPresenceFailed =>
        Get("VRInitializeException_Init_HmdNotFoundPresenceFailed");
    public static string VRInitializeException_Init_VRMonitorNotFound =>
        Get("VRInitializeException_Init_VRMonitorNotFound");
    public static string VRInitializeException_Init_VRMonitorStartupFailed =>
        Get("VRInitializeException_Init_VRMonitorStartupFailed");
    public static string VRInitializeException_Init_LowPowerWatchdogNotSupported =>
        Get("VRInitializeException_Init_LowPowerWatchdogNotSupported");
    public static string VRInitializeException_Init_InvalidApplicationType =>
        Get("VRInitializeException_Init_InvalidApplicationType");
    public static string VRInitializeException_Init_NotAvailableToWatchdogApps =>
        Get("VRInitializeException_Init_NotAvailableToWatchdogApps");
    public static string VRInitializeException_Init_WatchdogDisabledInSettings =>
        Get("VRInitializeException_Init_WatchdogDisabledInSettings");
    public static string VRInitializeException_Init_VRDashboardNotFound =>
        Get("VRInitializeException_Init_VRDashboardNotFound");
    public static string VRInitializeException_Init_VRDashboardStartupFailed =>
        Get("VRInitializeException_Init_VRDashboardStartupFailed");
    public static string VRInitializeException_Init_VRHomeNotFound =>
        Get("VRInitializeException_Init_VRHomeNotFound");
    public static string VRInitializeException_Init_VRHomeStartupFailed =>
        Get("VRInitializeException_Init_VRHomeStartupFailed");
    public static string VRInitializeException_Init_RebootingBusy =>
        Get("VRInitializeException_Init_RebootingBusy");
    public static string VRInitializeException_Init_FirmwareUpdateBusy =>
        Get("VRInitializeException_Init_FirmwareUpdateBusy");
    public static string VRInitializeException_Init_FirmwareRecoveryBusy =>
        Get("VRInitializeException_Init_FirmwareRecoveryBusy");
    public static string VRInitializeException_Init_USBServiceBusy =>
        Get("VRInitializeException_Init_USBServiceBusy");
    public static string VRInitializeException_Init_VRWebHelperStartupFailed =>
        Get("VRInitializeException_Init_VRWebHelperStartupFailed");
    public static string VRInitializeException_Init_TrackerManagerInitFailed =>
        Get("VRInitializeException_Init_TrackerManagerInitFailed");
    public static string VRInitializeException_Init_AlreadyRunning =>
        Get("VRInitializeException_Init_AlreadyRunning");
    public static string VRInitializeException_Init_FailedForVrMonitor =>
        Get("VRInitializeException_Init_FailedForVrMonitor");
    public static string VRInitializeException_Init_PropertyManagerInitFailed =>
        Get("VRInitializeException_Init_PropertyManagerInitFailed");
    public static string VRInitializeException_Init_WebServerFailed =>
        Get("VRInitializeException_Init_WebServerFailed");
    public static string VRInitializeException_Init_IllegalTypeTransition =>
        Get("VRInitializeException_Init_IllegalTypeTransition");
    public static string VRInitializeException_Init_MismatchedRuntimes =>
        Get("VRInitializeException_Init_MismatchedRuntimes");
    public static string VRInitializeException_Init_InvalidProcessId =>
        Get("VRInitializeException_Init_InvalidProcessId");
    public static string VRInitializeException_Init_VRServiceStartupFailed =>
        Get("VRInitializeException_Init_VRServiceStartupFailed");
    public static string VRInitializeException_Init_PrismNeedsNewDrivers =>
        Get("VRInitializeException_Init_PrismNeedsNewDrivers");
    public static string VRInitializeException_Init_PrismStartupTimedOut =>
        Get("VRInitializeException_Init_PrismStartupTimedOut");
    public static string VRInitializeException_Init_CouldNotStartPrism =>
        Get("VRInitializeException_Init_CouldNotStartPrism");
    public static string VRInitializeException_Init_PrismExitedUnexpectedly =>
        Get("VRInitializeException_Init_PrismExitedUnexpectedly");
    public static string VRInitializeException_Steam_SteamInstallationNotFound =>
        Get("VRInitializeException_Steam_SteamInstallationNotFound");
    public static string VRInitializeException_Driver_Failed =>
        Get("VRInitializeException_Driver_Failed");
    public static string VRInitializeException_Driver_Unknown =>
        Get("VRInitializeException_Driver_Unknown");
    public static string VRInitializeException_Driver_HmdUnknown =>
        Get("VRInitializeException_Driver_HmdUnknown");
    public static string VRInitializeException_Driver_NotLoaded =>
        Get("VRInitializeException_Driver_NotLoaded");
    public static string VRInitializeException_Driver_RuntimeOutOfDate =>
        Get("VRInitializeException_Driver_RuntimeOutOfDate");
    public static string VRInitializeException_Driver_HmdInUse =>
        Get("VRInitializeException_Driver_HmdInUse");
    public static string VRInitializeException_Driver_NotCalibrated =>
        Get("VRInitializeException_Driver_NotCalibrated");
    public static string VRInitializeException_Driver_CalibrationInvalid =>
        Get("VRInitializeException_Driver_CalibrationInvalid");
    public static string VRInitializeException_Driver_HmdDisplayNotFound =>
        Get("VRInitializeException_Driver_HmdDisplayNotFound");
    public static string VRInitializeException_Driver_TrackedDeviceInterfaceUnknown =>
        Get("VRInitializeException_Driver_TrackedDeviceInterfaceUnknown");
    public static string VRInitializeException_Driver_HmdDriverIdOutOfBounds =>
        Get("VRInitializeException_Driver_HmdDriverIdOutOfBounds");
    public static string VRInitializeException_Driver_HmdDisplayMirrored =>
        Get("VRInitializeException_Driver_HmdDisplayMirrored");
    public static string VRInitializeException_Driver_HmdDisplayNotFoundLaptop =>
        Get("VRInitializeException_Driver_HmdDisplayNotFoundLaptop");
    public static string VRInitializeException_IPC_ServerInitFailed =>
        Get("VRInitializeException_IPC_ServerInitFailed");
    public static string VRInitializeException_IPC_ConnectFailed =>
        Get("VRInitializeException_IPC_ConnectFailed");
    public static string VRInitializeException_IPC_SharedStateInitFailed =>
        Get("VRInitializeException_IPC_SharedStateInitFailed");
    public static string VRInitializeException_IPC_CompositorInitFailed =>
        Get("VRInitializeException_IPC_CompositorInitFailed");
    public static string VRInitializeException_IPC_MutexInitFailed =>
        Get("VRInitializeException_IPC_MutexInitFailed");
    public static string VRInitializeException_IPC_Failed =>
        Get("VRInitializeException_IPC_Failed");
    public static string VRInitializeException_IPC_CompositorConnectFailed =>
        Get("VRInitializeException_IPC_CompositorConnectFailed");
    public static string VRInitializeException_IPC_CompositorInvalidConnectResponse =>
        Get("VRInitializeException_IPC_CompositorInvalidConnectResponse");
    public static string VRInitializeException_IPC_ConnectFailedAfterMultipleAttempts =>
        Get("VRInitializeException_IPC_ConnectFailedAfterMultipleAttempts");
    public static string VRInitializeException_IPC_ConnectFailedAfterTargetExited =>
        Get("VRInitializeException_IPC_ConnectFailedAfterTargetExited");
    public static string VRInitializeException_IPC_NamespaceUnavailable =>
        Get("VRInitializeException_IPC_NamespaceUnavailable");
    public static string VRInitializeException_Compositor_Failed =>
        Get("VRInitializeException_Compositor_Failed");
    public static string VRInitializeException_Compositor_D3D11HardwareRequired =>
        Get("VRInitializeException_Compositor_D3D11HardwareRequired");
    public static string VRInitializeException_Compositor_FirmwareRequiresUpdate =>
        Get("VRInitializeException_Compositor_FirmwareRequiresUpdate");
    public static string VRInitializeException_Compositor_OverlayInitFailed =>
        Get("VRInitializeException_Compositor_OverlayInitFailed");
    public static string VRInitializeException_Compositor_ScreenshotsInitFailed =>
        Get("VRInitializeException_Compositor_ScreenshotsInitFailed");
    public static string VRInitializeException_Compositor_UnableToCreateDevice =>
        Get("VRInitializeException_Compositor_UnableToCreateDevice");
    public static string VRInitializeException_Compositor_SharedStateIsNull =>
        Get("VRInitializeException_Compositor_SharedStateIsNull");
    public static string VRInitializeException_Compositor_NotificationManagerIsNull =>
        Get("VRInitializeException_Compositor_NotificationManagerIsNull");
    public static string VRInitializeException_Compositor_ResourceManagerClientIsNull =>
        Get("VRInitializeException_Compositor_ResourceManagerClientIsNull");
    public static string VRInitializeException_Compositor_MessageOverlaySharedStateInitFailure =>
        Get("VRInitializeException_Compositor_MessageOverlaySharedStateInitFailure");
    public static string VRInitializeException_Compositor_PropertiesInterfaceIsNull =>
        Get("VRInitializeException_Compositor_PropertiesInterfaceIsNull");
    public static string VRInitializeException_Compositor_CreateFullscreenWindowFailed =>
        Get("VRInitializeException_Compositor_CreateFullscreenWindowFailed");
    public static string VRInitializeException_Compositor_SettingsInterfaceIsNull =>
        Get("VRInitializeException_Compositor_SettingsInterfaceIsNull");
    public static string VRInitializeException_Compositor_FailedToShowWindow =>
        Get("VRInitializeException_Compositor_FailedToShowWindow");
    public static string VRInitializeException_Compositor_DistortInterfaceIsNull =>
        Get("VRInitializeException_Compositor_DistortInterfaceIsNull");
    public static string VRInitializeException_Compositor_DisplayFrequencyFailure =>
        Get("VRInitializeException_Compositor_DisplayFrequencyFailure");
    public static string VRInitializeException_Compositor_RendererInitializationFailed =>
        Get("VRInitializeException_Compositor_RendererInitializationFailed");
    public static string VRInitializeException_Compositor_DXGIFactoryInterfaceIsNull =>
        Get("VRInitializeException_Compositor_DXGIFactoryInterfaceIsNull");
    public static string VRInitializeException_Compositor_DXGIFactoryCreateFailed =>
        Get("VRInitializeException_Compositor_DXGIFactoryCreateFailed");
    public static string VRInitializeException_Compositor_DXGIFactoryQueryFailed =>
        Get("VRInitializeException_Compositor_DXGIFactoryQueryFailed");
    public static string VRInitializeException_Compositor_InvalidAdapterDesktop =>
        Get("VRInitializeException_Compositor_InvalidAdapterDesktop");
    public static string VRInitializeException_Compositor_InvalidHmdAttachment =>
        Get("VRInitializeException_Compositor_InvalidHmdAttachment");
    public static string VRInitializeException_Compositor_InvalidOutputDesktop =>
        Get("VRInitializeException_Compositor_InvalidOutputDesktop");
    public static string VRInitializeException_Compositor_InvalidDeviceProvided =>
        Get("VRInitializeException_Compositor_InvalidDeviceProvided");
    public static string VRInitializeException_Compositor_D3D11RendererInitializationFailed =>
        Get("VRInitializeException_Compositor_D3D11RendererInitializationFailed");
    public static string VRInitializeException_Compositor_FailedToFindDisplayMode =>
        Get("VRInitializeException_Compositor_FailedToFindDisplayMode");
    public static string VRInitializeException_Compositor_FailedToCreateSwapChain =>
        Get("VRInitializeException_Compositor_FailedToCreateSwapChain");
    public static string VRInitializeException_Compositor_FailedToGetBackBuffer =>
        Get("VRInitializeException_Compositor_FailedToGetBackBuffer");
    public static string VRInitializeException_Compositor_FailedToCreateRenderTarget =>
        Get("VRInitializeException_Compositor_FailedToCreateRenderTarget");
    public static string VRInitializeException_Compositor_FailedToCreateDXGI2SwapChain =>
        Get("VRInitializeException_Compositor_FailedToCreateDXGI2SwapChain");
    public static string VRInitializeException_Compositor_FailedtoGetDXGI2BackBuffer =>
        Get("VRInitializeException_Compositor_FailedtoGetDXGI2BackBuffer");
    public static string VRInitializeException_Compositor_FailedToCreateDXGI2RenderTarget =>
        Get("VRInitializeException_Compositor_FailedToCreateDXGI2RenderTarget");
    public static string VRInitializeException_Compositor_FailedToGetDXGIDeviceInterface =>
        Get("VRInitializeException_Compositor_FailedToGetDXGIDeviceInterface");
    public static string VRInitializeException_Compositor_SelectDisplayMode =>
        Get("VRInitializeException_Compositor_SelectDisplayMode");
    public static string VRInitializeException_Compositor_FailedToCreateNvAPIRenderTargets =>
        Get("VRInitializeException_Compositor_FailedToCreateNvAPIRenderTargets");
    public static string VRInitializeException_Compositor_NvAPISetDisplayMode =>
        Get("VRInitializeException_Compositor_NvAPISetDisplayMode");
    public static string VRInitializeException_Compositor_FailedToCreateDirectModeDisplay =>
        Get("VRInitializeException_Compositor_FailedToCreateDirectModeDisplay");
    public static string VRInitializeException_Compositor_InvalidHmdPropertyContainer =>
        Get("VRInitializeException_Compositor_InvalidHmdPropertyContainer");
    public static string VRInitializeException_Compositor_UpdateDisplayFrequency =>
        Get("VRInitializeException_Compositor_UpdateDisplayFrequency");
    public static string VRInitializeException_Compositor_CreateRasterizerState =>
        Get("VRInitializeException_Compositor_CreateRasterizerState");
    public static string VRInitializeException_Compositor_CreateWireframeRasterizerState =>
        Get("VRInitializeException_Compositor_CreateWireframeRasterizerState");
    public static string VRInitializeException_Compositor_CreateSamplerState =>
        Get("VRInitializeException_Compositor_CreateSamplerState");
    public static string VRInitializeException_Compositor_CreateClampToBorderSamplerState =>
        Get("VRInitializeException_Compositor_CreateClampToBorderSamplerState");
    public static string VRInitializeException_Compositor_CreateAnisoSamplerState =>
        Get("VRInitializeException_Compositor_CreateAnisoSamplerState");
    public static string VRInitializeException_Compositor_CreateOverlaySamplerState =>
        Get("VRInitializeException_Compositor_CreateOverlaySamplerState");
    public static string VRInitializeException_Compositor_CreatePanoramaSamplerState =>
        Get("VRInitializeException_Compositor_CreatePanoramaSamplerState");
    public static string VRInitializeException_Compositor_CreateFontSamplerState =>
        Get("VRInitializeException_Compositor_CreateFontSamplerState");
    public static string VRInitializeException_Compositor_CreateNoBlendState =>
        Get("VRInitializeException_Compositor_CreateNoBlendState");
    public static string VRInitializeException_Compositor_CreateBlendState =>
        Get("VRInitializeException_Compositor_CreateBlendState");
    public static string VRInitializeException_Compositor_CreateAlphaBlendState =>
        Get("VRInitializeException_Compositor_CreateAlphaBlendState");
    public static string VRInitializeException_Compositor_CreateBlendStateMaskR =>
        Get("VRInitializeException_Compositor_CreateBlendStateMaskR");
    public static string VRInitializeException_Compositor_CreateBlendStateMaskG =>
        Get("VRInitializeException_Compositor_CreateBlendStateMaskG");
    public static string VRInitializeException_Compositor_CreateBlendStateMaskB =>
        Get("VRInitializeException_Compositor_CreateBlendStateMaskB");
    public static string VRInitializeException_Compositor_CreateDepthStencilState =>
        Get("VRInitializeException_Compositor_CreateDepthStencilState");
    public static string VRInitializeException_Compositor_CreateDepthStencilStateNoWrite =>
        Get("VRInitializeException_Compositor_CreateDepthStencilStateNoWrite");
    public static string VRInitializeException_Compositor_CreateDepthStencilStateNoDepth =>
        Get("VRInitializeException_Compositor_CreateDepthStencilStateNoDepth");
    public static string VRInitializeException_Compositor_CreateFlushTexture =>
        Get("VRInitializeException_Compositor_CreateFlushTexture");
    public static string VRInitializeException_Compositor_CreateDistortionSurfaces =>
        Get("VRInitializeException_Compositor_CreateDistortionSurfaces");
    public static string VRInitializeException_Compositor_CreateConstantBuffer =>
        Get("VRInitializeException_Compositor_CreateConstantBuffer");
    public static string VRInitializeException_Compositor_CreateHmdPoseConstantBuffer =>
        Get("VRInitializeException_Compositor_CreateHmdPoseConstantBuffer");
    public static string VRInitializeException_Compositor_CreateHmdPoseStagingConstantBuffer =>
        Get("VRInitializeException_Compositor_CreateHmdPoseStagingConstantBuffer");
    public static string VRInitializeException_Compositor_CreateSharedFrameInfoConstantBuffer =>
        Get("VRInitializeException_Compositor_CreateSharedFrameInfoConstantBuffer");
    public static string VRInitializeException_Compositor_CreateOverlayConstantBuffer =>
        Get("VRInitializeException_Compositor_CreateOverlayConstantBuffer");
    public static string VRInitializeException_Compositor_CreateSceneTextureIndexConstantBuffer =>
        Get("VRInitializeException_Compositor_CreateSceneTextureIndexConstantBuffer");
    public static string VRInitializeException_Compositor_CreateReadableSceneTextureIndexConstantBuffer =>
        Get("VRInitializeException_Compositor_CreateReadableSceneTextureIndexConstantBuffer");
    public static string VRInitializeException_Compositor_CreateLayerGraphicsTextureIndexConstantBuffer =>
        Get("VRInitializeException_Compositor_CreateLayerGraphicsTextureIndexConstantBuffer");
    public static string VRInitializeException_Compositor_CreateLayerComputeTextureIndexConstantBuffer =>
        Get("VRInitializeException_Compositor_CreateLayerComputeTextureIndexConstantBuffer");
    public static string VRInitializeException_Compositor_CreateLayerComputeSceneTextureIndexConstantBuffer =>
        Get("VRInitializeException_Compositor_CreateLayerComputeSceneTextureIndexConstantBuffer");
    public static string VRInitializeException_Compositor_CreateComputeHmdPoseConstantBuffer =>
        Get("VRInitializeException_Compositor_CreateComputeHmdPoseConstantBuffer");
    public static string VRInitializeException_Compositor_CreateGeomConstantBuffer =>
        Get("VRInitializeException_Compositor_CreateGeomConstantBuffer");
    public static string VRInitializeException_Compositor_CreatePanelMaskConstantBuffer =>
        Get("VRInitializeException_Compositor_CreatePanelMaskConstantBuffer");
    public static string VRInitializeException_Compositor_CreatePixelSimUBO =>
        Get("VRInitializeException_Compositor_CreatePixelSimUBO");
    public static string VRInitializeException_Compositor_CreateMSAARenderTextures =>
        Get("VRInitializeException_Compositor_CreateMSAARenderTextures");
    public static string VRInitializeException_Compositor_CreateResolveRenderTextures =>
        Get("VRInitializeException_Compositor_CreateResolveRenderTextures");
    public static string VRInitializeException_Compositor_CreateComputeResolveRenderTextures =>
        Get("VRInitializeException_Compositor_CreateComputeResolveRenderTextures");
    public static string VRInitializeException_Compositor_CreateDriverDirectModeResolveTextures =>
        Get("VRInitializeException_Compositor_CreateDriverDirectModeResolveTextures");
    public static string VRInitializeException_Compositor_OpenDriverDirectModeResolveTextures =>
        Get("VRInitializeException_Compositor_OpenDriverDirectModeResolveTextures");
    public static string VRInitializeException_Compositor_CreateFallbackSyncTexture =>
        Get("VRInitializeException_Compositor_CreateFallbackSyncTexture");
    public static string VRInitializeException_Compositor_ShareFallbackSyncTexture =>
        Get("VRInitializeException_Compositor_ShareFallbackSyncTexture");
    public static string VRInitializeException_Compositor_CreateOverlayIndexBuffer =>
        Get("VRInitializeException_Compositor_CreateOverlayIndexBuffer");
    public static string VRInitializeException_Compositor_CreateOverlayVertexBuffer =>
        Get("VRInitializeException_Compositor_CreateOverlayVertexBuffer");
    public static string VRInitializeException_Compositor_CreateTextVertexBuffer =>
        Get("VRInitializeException_Compositor_CreateTextVertexBuffer");
    public static string VRInitializeException_Compositor_CreateTextIndexBuffer =>
        Get("VRInitializeException_Compositor_CreateTextIndexBuffer");
    public static string VRInitializeException_Compositor_CreateMirrorTextures =>
        Get("VRInitializeException_Compositor_CreateMirrorTextures");
    public static string VRInitializeException_Compositor_CreateLastFrameRenderTexture =>
        Get("VRInitializeException_Compositor_CreateLastFrameRenderTexture");
    public static string VRInitializeException_Compositor_CreateMirrorOverlay =>
        Get("VRInitializeException_Compositor_CreateMirrorOverlay");
    public static string VRInitializeException_Compositor_FailedToCreateVirtualDisplayBackbuffer =>
        Get("VRInitializeException_Compositor_FailedToCreateVirtualDisplayBackbuffer");
    public static string VRInitializeException_Compositor_DisplayModeNotSupported =>
        Get("VRInitializeException_Compositor_DisplayModeNotSupported");
    public static string VRInitializeException_Compositor_CreateOverlayInvalidCall =>
        Get("VRInitializeException_Compositor_CreateOverlayInvalidCall");
    public static string VRInitializeException_Compositor_CreateOverlayAlreadyInitialized =>
        Get("VRInitializeException_Compositor_CreateOverlayAlreadyInitialized");
    public static string VRInitializeException_Compositor_FailedToCreateMailbox =>
        Get("VRInitializeException_Compositor_FailedToCreateMailbox");
    public static string VRInitializeException_Compositor_WindowInterfaceIsNull =>
        Get("VRInitializeException_Compositor_WindowInterfaceIsNull");
    public static string VRInitializeException_Compositor_SystemLayerCreateInstance =>
        Get("VRInitializeException_Compositor_SystemLayerCreateInstance");
    public static string VRInitializeException_Compositor_SystemLayerCreateSession =>
        Get("VRInitializeException_Compositor_SystemLayerCreateSession");
    public static string VRInitializeException_VendorSpecific_UnableToConnectToOculusRuntime =>
        Get("VRInitializeException_VendorSpecific_UnableToConnectToOculusRuntime");
    public static string VRInitializeException_VendorSpecific_WindowsNotInDevMode =>
        Get("VRInitializeException_VendorSpecific_WindowsNotInDevMode");
    public static string VRInitializeException_VendorSpecific_HmdFound_CantOpenDevice =>
        Get("VRInitializeException_VendorSpecific_HmdFound_CantOpenDevice");
    public static string VRInitializeException_VendorSpecific_HmdFound_UnableToRequestConfigStart =>
        Get("VRInitializeException_VendorSpecific_HmdFound_UnableToRequestConfigStart");
    public static string VRInitializeException_VendorSpecific_HmdFound_NoStoredConfig =>
        Get("VRInitializeException_VendorSpecific_HmdFound_NoStoredConfig");
    public static string VRInitializeException_VendorSpecific_HmdFound_ConfigTooBig =>
        Get("VRInitializeException_VendorSpecific_HmdFound_ConfigTooBig");
    public static string VRInitializeException_VendorSpecific_HmdFound_ConfigTooSmall =>
        Get("VRInitializeException_VendorSpecific_HmdFound_ConfigTooSmall");
    public static string VRInitializeException_VendorSpecific_HmdFound_UnableToInitZLib =>
        Get("VRInitializeException_VendorSpecific_HmdFound_UnableToInitZLib");
    public static string VRInitializeException_VendorSpecific_HmdFound_CantReadFirmwareVersion =>
        Get("VRInitializeException_VendorSpecific_HmdFound_CantReadFirmwareVersion");
    public static string VRInitializeException_VendorSpecific_HmdFound_UnableToSendUserDataStart =>
        Get("VRInitializeException_VendorSpecific_HmdFound_UnableToSendUserDataStart");
    public static string VRInitializeException_VendorSpecific_HmdFound_UnableToGetUserDataStart =>
        Get("VRInitializeException_VendorSpecific_HmdFound_UnableToGetUserDataStart");
    public static string VRInitializeException_VendorSpecific_HmdFound_UnableToGetUserDataNext =>
        Get("VRInitializeException_VendorSpecific_HmdFound_UnableToGetUserDataNext");
    public static string VRInitializeException_VendorSpecific_HmdFound_UserDataAddressRange =>
        Get("VRInitializeException_VendorSpecific_HmdFound_UserDataAddressRange");
    public static string VRInitializeException_VendorSpecific_HmdFound_UserDataError =>
        Get("VRInitializeException_VendorSpecific_HmdFound_UserDataError");
    public static string VRInitializeException_VendorSpecific_HmdFound_ConfigFailedSanityCheck =>
        Get("VRInitializeException_VendorSpecific_HmdFound_ConfigFailedSanityCheck");
    public static string VRInitializeException_VendorSpecific_OculusRuntimeBadInstall =>
        Get("VRInitializeException_VendorSpecific_OculusRuntimeBadInstall");
    public static string VRInitializeException_UnexpectedError =>
        Get("VRInitializeException_UnexpectedError");
    public static string VRApplicationException_AppKeyAlreadyExists =>
        Get("VRApplicationException_AppKeyAlreadyExists");
    public static string VRApplicationException_NoManifest =>
        Get("VRApplicationException_NoManifest");
    public static string VRApplicationException_NoApplication =>
        Get("VRApplicationException_NoApplication");
    public static string VRApplicationException_InvalidIndex =>
        Get("VRApplicationException_InvalidIndex");
    public static string VRApplicationException_UnknownApplication =>
        Get("VRApplicationException_UnknownApplication");
    public static string VRApplicationException_IPCFailed =>
        Get("VRApplicationException_IPCFailed");
    public static string VRApplicationException_ApplicationAlreadyRunning =>
        Get("VRApplicationException_ApplicationAlreadyRunning");
    public static string VRApplicationException_InvalidManifest =>
        Get("VRApplicationException_InvalidManifest");
    public static string VRApplicationException_InvalidApplication =>
        Get("VRApplicationException_InvalidApplication");
    public static string VRApplicationException_LaunchFailed =>
        Get("VRApplicationException_LaunchFailed");
    public static string VRApplicationException_ApplicationAlreadyStarting =>
        Get("VRApplicationException_ApplicationAlreadyStarting");
    public static string VRApplicationException_LaunchInProgress =>
        Get("VRApplicationException_LaunchInProgress");
    public static string VRApplicationException_OldApplicationQuitting =>
        Get("VRApplicationException_OldApplicationQuitting");
    public static string VRApplicationException_TransitionAborted =>
        Get("VRApplicationException_TransitionAborted");
    public static string VRApplicationException_IsTemplate =>
        Get("VRApplicationException_IsTemplate");
    public static string VRApplicationException_SteamVRIsExiting =>
        Get("VRApplicationException_SteamVRIsExiting");
    public static string VRApplicationException_WaitingForChaperone =>
        Get("VRApplicationException_WaitingForChaperone");
    public static string VRApplicationException_BufferTooSmall =>
        Get("VRApplicationException_BufferTooSmall");
    public static string VRApplicationException_PropertyNotSet =>
        Get("VRApplicationException_PropertyNotSet");
    public static string VRApplicationException_UnknownProperty =>
        Get("VRApplicationException_UnknownProperty");
    public static string VRApplicationException_InvalidParameter =>
        Get("VRApplicationException_InvalidParameter");
    public static string VRApplicationException_NotImplemented =>
        Get("VRApplicationException_NotImplemented");
    public static string VRApplicationException_UnexpectedError =>
        Get("VRApplicationException_UnexpectedError");
    public static string VROverlayException_UnknownOverlay =>
        Get("VROverlayException_UnknownOverlay");
    public static string VROverlayException_InvalidHandle =>
        Get("VROverlayException_InvalidHandle");
    public static string VROverlayException_PermissionDenied =>
        Get("VROverlayException_PermissionDenied");
    public static string VROverlayException_OverlayLimitExceeded =>
        Get("VROverlayException_OverlayLimitExceeded");
    public static string VROverlayException_WrongVisibilityType =>
        Get("VROverlayException_WrongVisibilityType");
    public static string VROverlayException_KeyTooLong => Get("VROverlayException_KeyTooLong");
    public static string VROverlayException_NameTooLong => Get("VROverlayException_NameTooLong");
    public static string VROverlayException_KeyInUse => Get("VROverlayException_KeyInUse");
    public static string VROverlayException_WrongTransformType =>
        Get("VROverlayException_WrongTransformType");
    public static string VROverlayException_InvalidTrackedDevice =>
        Get("VROverlayException_InvalidTrackedDevice");
    public static string VROverlayException_InvalidParameter =>
        Get("VROverlayException_InvalidParameter");
    public static string VROverlayException_ThumbnailCantBeDestroyed =>
        Get("VROverlayException_ThumbnailCantBeDestroyed");
    public static string VROverlayException_ArrayTooSmall =>
        Get("VROverlayException_ArrayTooSmall");
    public static string VROverlayException_RequestFailed =>
        Get("VROverlayException_RequestFailed");
    public static string VROverlayException_InvalidTexture =>
        Get("VROverlayException_InvalidTexture");
    public static string VROverlayException_UnableToLoadFile =>
        Get("VROverlayException_UnableToLoadFile");
    public static string VROverlayException_KeyboardAlreadyInUse =>
        Get("VROverlayException_KeyboardAlreadyInUse");
    public static string VROverlayException_NoNeighbor => Get("VROverlayException_NoNeighbor");
    public static string VROverlayException_TooManyMaskPrimitives =>
        Get("VROverlayException_TooManyMaskPrimitives");
    public static string VROverlayException_BadMaskPrimitive =>
        Get("VROverlayException_BadMaskPrimitive");
    public static string VROverlayException_TextureAlreadyLocked =>
        Get("VROverlayException_TextureAlreadyLocked");
    public static string VROverlayException_TextureLockCapacityReached =>
        Get("VROverlayException_TextureLockCapacityReached");
    public static string VROverlayException_TextureNotLocked =>
        Get("VROverlayException_TextureNotLocked");
    public static string VROverlayException_UnexpectedError =>
        Get("VROverlayException_UnexpectedError");
    public static string VRCompositorException_RequestFailed =>
        Get("VRCompositorException_RequestFailed");
    public static string VRCompositorException_IncompatibleVersion =>
        Get("VRCompositorException_IncompatibleVersion");
    public static string VRCompositorException_DoNotHaveFocus =>
        Get("VRCompositorException_DoNotHaveFocus");
    public static string VRCompositorException_InvalidTexture =>
        Get("VRCompositorException_InvalidTexture");
    public static string VRCompositorException_IsNotSceneApplication =>
        Get("VRCompositorException_IsNotSceneApplication");
    public static string VRCompositorException_TextureIsOnWrongDevice =>
        Get("VRCompositorException_TextureIsOnWrongDevice");
    public static string VRCompositorException_TextureUsesUnsupportedFormat =>
        Get("VRCompositorException_TextureUsesUnsupportedFormat");
    public static string VRCompositorException_SharedTexturesNotSupported =>
        Get("VRCompositorException_SharedTexturesNotSupported");
    public static string VRCompositorException_IndexOutOfRange =>
        Get("VRCompositorException_IndexOutOfRange");
    public static string VRCompositorException_AlreadySubmitted =>
        Get("VRCompositorException_AlreadySubmitted");
    public static string VRCompositorException_InvalidBounds =>
        Get("VRCompositorException_InvalidBounds");
    public static string VRCompositorException_AlreadySet =>
        Get("VRCompositorException_AlreadySet");
    public static string VRCompositorException_UnexpectedError =>
        Get("VRCompositorException_UnexpectedError");
    public static string VRInputException_NameNotFound => Get("VRInputException_NameNotFound");
    public static string VRInputException_WrongType => Get("VRInputException_WrongType");
    public static string VRInputException_InvalidHandle => Get("VRInputException_InvalidHandle");
    public static string VRInputException_InvalidParam => Get("VRInputException_InvalidParam");
    public static string VRInputException_NoSteam => Get("VRInputException_NoSteam");
    public static string VRInputException_MaxCapacityReached =>
        Get("VRInputException_MaxCapacityReached");
    public static string VRInputException_IPCError => Get("VRInputException_IPCError");
    public static string VRInputException_NoActiveActionSet =>
        Get("VRInputException_NoActiveActionSet");
    public static string VRInputException_InvalidDevice => Get("VRInputException_InvalidDevice");
    public static string VRInputException_InvalidSkeleton =>
        Get("VRInputException_InvalidSkeleton");
    public static string VRInputException_InvalidBoneCount =>
        Get("VRInputException_InvalidBoneCount");
    public static string VRInputException_InvalidCompressedData =>
        Get("VRInputException_InvalidCompressedData");
    public static string VRInputException_NoData => Get("VRInputException_NoData");
    public static string VRInputException_BufferTooSmall => Get("VRInputException_BufferTooSmall");
    public static string VRInputException_MismatchedActionManifest =>
        Get("VRInputException_MismatchedActionManifest");
    public static string VRInputException_MissingSkeletonData =>
        Get("VRInputException_MissingSkeletonData");
    public static string VRInputException_InvalidBoneIndex =>
        Get("VRInputException_InvalidBoneIndex");
    public static string VRInputException_InvalidPriority =>
        Get("VRInputException_InvalidPriority");
    public static string VRInputException_PermissionDenied =>
        Get("VRInputException_PermissionDenied");
    public static string VRInputException_InvalidRenderModel =>
        Get("VRInputException_InvalidRenderModel");
    public static string VRInputException_UnexpectedError =>
        Get("VRInputException_UnexpectedError");
    public static string VRNotificationException_InvalidNotificationId =>
        Get("VRNotificationException_InvalidNotificationId");
    public static string VRNotificationException_NotificationQueueFull =>
        Get("VRNotificationException_NotificationQueueFull");
    public static string VRNotificationException_InvalidOverlayHandle =>
        Get("VRNotificationException_InvalidOverlayHandle");
    public static string VRNotificationException_SystemWithUserValueAlreadyExists =>
        Get("VRNotificationException_SystemWithUserValueAlreadyExists");
    public static string VRNotificationException_ServiceUnavailable =>
        Get("VRNotificationException_ServiceUnavailable");
    public static string VRNotificationException_UnexpectedError =>
        Get("VRNotificationException_UnexpectedError");
    public static string VRRenderModelException_Loading => Get("VRRenderModelException_Loading");
    public static string VRRenderModelException_NotSupported =>
        Get("VRRenderModelException_NotSupported");
    public static string VRRenderModelException_InvalidArg =>
        Get("VRRenderModelException_InvalidArg");
    public static string VRRenderModelException_InvalidModel =>
        Get("VRRenderModelException_InvalidModel");
    public static string VRRenderModelException_NoShapes => Get("VRRenderModelException_NoShapes");
    public static string VRRenderModelException_MultipleShapes =>
        Get("VRRenderModelException_MultipleShapes");
    public static string VRRenderModelException_TooManyVertices =>
        Get("VRRenderModelException_TooManyVertices");
    public static string VRRenderModelException_MultipleTextures =>
        Get("VRRenderModelException_MultipleTextures");
    public static string VRRenderModelException_BufferTooSmall =>
        Get("VRRenderModelException_BufferTooSmall");
    public static string VRRenderModelException_NotEnoughNormals =>
        Get("VRRenderModelException_NotEnoughNormals");
    public static string VRRenderModelException_NotEnoughTexCoords =>
        Get("VRRenderModelException_NotEnoughTexCoords");
    public static string VRRenderModelException_InvalidTexture =>
        Get("VRRenderModelException_InvalidTexture");
    public static string VRRenderModelException_UnexpectedError =>
        Get("VRRenderModelException_UnexpectedError");
    public static string VRScreenshotException_None => Get("VRScreenshotException_None");
    public static string VRScreenshotException_RequestFailed =>
        Get("VRScreenshotException_RequestFailed");
    public static string VRScreenshotException_IncompatibleVersion =>
        Get("VRScreenshotException_IncompatibleVersion");
    public static string VRScreenshotException_NotFound => Get("VRScreenshotException_NotFound");
    public static string VRScreenshotException_BufferTooSmall =>
        Get("VRScreenshotException_BufferTooSmall");
    public static string VRScreenshotException_ScreenshotAlreadyInProgress =>
        Get("VRScreenshotException_ScreenshotAlreadyInProgress");
    public static string VRScreenshotException_UnexpectedError =>
        Get("VRScreenshotException_UnexpectedError");
    public static string VRSettingsException_None => Get("VRSettingsException_None");
    public static string VRSettingsException_IPCFailed => Get("VRSettingsException_IPCFailed");
    public static string VRSettingsException_WriteFailed => Get("VRSettingsException_WriteFailed");
    public static string VRSettingsException_ReadFailed => Get("VRSettingsException_ReadFailed");
    public static string VRSettingsException_JsonParseFailed =>
        Get("VRSettingsException_JsonParseFailed");
    public static string VRSettingsException_UnsetSettingHasNoDefault =>
        Get("VRSettingsException_UnsetSettingHasNoDefault");
    public static string VRSettingsException_AccessDenied =>
        Get("VRSettingsException_AccessDenied");
    public static string VRSettingsException_UnexpectedError =>
        Get("VRSettingsException_UnexpectedError");
    public static string TrackedPropertyException_TrackedProp_Success =>
        Get("TrackedPropertyException_TrackedProp_Success");
    public static string TrackedPropertyException_TrackedProp_WrongDataType =>
        Get("TrackedPropertyException_TrackedProp_WrongDataType");
    public static string TrackedPropertyException_TrackedProp_WrongDeviceClass =>
        Get("TrackedPropertyException_TrackedProp_WrongDeviceClass");
    public static string TrackedPropertyException_TrackedProp_BufferTooSmall =>
        Get("TrackedPropertyException_TrackedProp_BufferTooSmall");
    public static string TrackedPropertyException_TrackedProp_UnknownProperty =>
        Get("TrackedPropertyException_TrackedProp_UnknownProperty");
    public static string TrackedPropertyException_TrackedProp_InvalidDevice =>
        Get("TrackedPropertyException_TrackedProp_InvalidDevice");
    public static string TrackedPropertyException_TrackedProp_CouldNotContactServer =>
        Get("TrackedPropertyException_TrackedProp_CouldNotContactServer");
    public static string TrackedPropertyException_TrackedProp_ValueNotProvidedByDevice =>
        Get("TrackedPropertyException_TrackedProp_ValueNotProvidedByDevice");
    public static string TrackedPropertyException_TrackedProp_StringExceedsMaximumLength =>
        Get("TrackedPropertyException_TrackedProp_StringExceedsMaximumLength");
    public static string TrackedPropertyException_TrackedProp_NotYetAvailable =>
        Get("TrackedPropertyException_TrackedProp_NotYetAvailable");
    public static string TrackedPropertyException_TrackedProp_PermissionDenied =>
        Get("TrackedPropertyException_TrackedProp_PermissionDenied");
    public static string TrackedPropertyException_TrackedProp_InvalidOperation =>
        Get("TrackedPropertyException_TrackedProp_InvalidOperation");
    public static string TrackedPropertyException_TrackedProp_CannotWriteToWildcards =>
        Get("TrackedPropertyException_TrackedProp_CannotWriteToWildcards");
    public static string TrackedPropertyException_TrackedProp_IPCReadFailure =>
        Get("TrackedPropertyException_TrackedProp_IPCReadFailure");
    public static string TrackedPropertyException_TrackedProp_OutOfMemory =>
        Get("TrackedPropertyException_TrackedProp_OutOfMemory");
    public static string TrackedPropertyException_TrackedProp_InvalidContainer =>
        Get("TrackedPropertyException_TrackedProp_InvalidContainer");
    public static string TrackedPropertyException_UnexpectedError =>
        Get("TrackedPropertyException_UnexpectedError");

    private static string Get(string key) =>
        ResourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? key;
}
