using System.Runtime.InteropServices;

namespace FloatSoda.OVR;

/// <summary>OpenVR のイベントを処理します。</summary>
/// <param name="vrEvent">OpenVR から渡されたイベント。</param>
public delegate void VREventHandler(in VREvent_t vrEvent);

/// <summary>ポーリングで取得した OpenVR のイベントを、イベント種別ごとに登録されたハンドラーへ振り分けます。</summary>
public abstract class VREventDispatcher
{
    /// <summary>OpenVR のポーリングメソッドに渡す、<see cref="VREvent_t"/> のアンマネージドサイズ(バイト単位)。</summary>
    protected static readonly uint EventSize = (uint)Marshal.SizeOf<VREvent_t>();
    private readonly Dictionary<EVREventType, List<VREventHandler>> _handlers = new();

    /// <summary>OpenVR のイベント種別にハンドラーを登録します。</summary>
    /// <param name="eventType">監視するイベント種別。</param>
    /// <param name="handler">イベントの発生時に呼び出すハンドラー。</param>
    public void Register(EVREventType eventType, VREventHandler handler)
    {
        if (!_handlers.TryGetValue(eventType, out var list))
            _handlers[eventType] = list = [];
        list.Add(handler);
    }

    /// <summary>OpenVR のイベント種別から、ハンドラーの登録を1件解除します。</summary>
    /// <param name="eventType">ハンドラーを解除するイベント種別。</param>
    /// <param name="handler">解除するハンドラー。</param>
    public void Unregister(EVREventType eventType, VREventHandler handler)
    {
        if (_handlers.TryGetValue(eventType, out var list))
            list.Remove(handler);
    }

    /// <summary>OpenVR のイベント種別に登録されたハンドラーをすべて解除します。</summary>
    /// <param name="eventType">すべてのハンドラーを解除するイベント種別。</param>
    public void Unregister(EVREventType eventType) => _handlers.Remove(eventType);

    /// <summary>種別が一致するハンドラーの一覧を複製し、その全件にイベントを渡します。</summary>
    /// <param name="vrEvent">ハンドラーに渡すイベント。</param>
    protected void Dispatch(VREvent_t vrEvent)
    {
        var eventType = (EVREventType)vrEvent.eventType;
        if (!_handlers.TryGetValue(eventType, out var list))
            return;
        foreach (var handler in list.ToList())
            handler(vrEvent);
    }

    /// <summary>対応する OpenVR のキューで待機しているイベントをすべて取り出し、ハンドラーへ振り分けます。</summary>
    public abstract void PollEvents();
}

/// <summary>プロセス全体で共有される OpenVR のシステムイベントキューからイベントを取り出します。</summary>
public class VRSystemEventDispatcher : VREventDispatcher
{
    /// <inheritdoc />
    public override void PollEvents()
    {
        var vrEvent = new VREvent_t();
        while (OpenVR.System.PollNextEvent(ref vrEvent, EventSize))
        {
            Dispatch(vrEvent);
        }
    }
}

/// <summary>特定のオーバーレイ宛てのイベントを取り出します。</summary>
/// <param name="overlayHandle">イベントキューをポーリングする OpenVR のオーバーレイハンドル。</param>
public class OverlayEventDispatcher(ulong overlayHandle) : VREventDispatcher
{
    /// <inheritdoc />
    public override void PollEvents()
    {
        var vrEvent = new VREvent_t();
        while (OpenVR.Overlay.PollNextOverlayEvent(overlayHandle, ref vrEvent, EventSize))
        {
            Dispatch(vrEvent);
        }
    }
}
