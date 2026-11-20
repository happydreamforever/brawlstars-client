// AUTO-RECONSTRUCTED CLIENT SOURCE
// Metadata + serialized-type recovery with reconstructed network behavior.
// Original source path recovered from client: Assets/_BrawlStars/Prefabs/Chat/ChatSocketClient.cs
// Metadata type index: 6782, token: 0x02000015

using System;
using System.Collections;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#else
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
#endif

public partial class ChatSocketClient : MonoBehaviour
{
    public Action OnConnected;
    public Action OnDisconnected;
    public object OnMessageReceived;
    public object ws;
    public string url;
    public bool isDestroying;
    public bool reconnecting;

    private bool connected;
#if UNITY_WEBGL && !UNITY_EDITOR
    private int nativeSocket = -1;
    [DllImport("__Internal")] private static extern int RWS_Connect(string socketUrl, string gameObjectName);
    [DllImport("__Internal")] private static extern void RWS_Send(int socketId, string message);
    [DllImport("__Internal")] private static extern void RWS_Close(int socketId);
#else
    private ClientWebSocket client;
    private CancellationTokenSource socketCancellation;
#endif

    public bool IsConnected { get { return connected; } }
    public void add_OnConnected(Action value) { OnConnected += value; }
    public void remove_OnConnected(Action value) { OnConnected -= value; }
    public void add_OnDisconnected(Action value) { OnDisconnected += value; }
    public void remove_OnDisconnected(Action value) { OnDisconnected -= value; }
    public void add_OnMessageReceived(object value)
    {
        var callback = value as Action<string>;
        if (callback == null) return;
        var old = OnMessageReceived as Action<string>;
        OnMessageReceived = old == null ? callback : old + callback;
    }
    public void remove_OnMessageReceived(object value)
    {
        var callback = value as Action<string>;
        var old = OnMessageReceived as Action<string>;
        if (callback != null && old != null) OnMessageReceived = old - callback;
    }

    public void Connect(string serverUrl)
    {
        if (string.IsNullOrEmpty(serverUrl)) return;
        url = serverUrl;
        isDestroying = false;
        reconnecting = false;
        DisconnectTransport(false);
#if UNITY_WEBGL && !UNITY_EDITOR
        nativeSocket = RWS_Connect(url, gameObject.name);
        ws = nativeSocket;
#else
        ConnectManaged();
#endif
    }

    public void Send(string message)
    {
        if (!connected || string.IsNullOrEmpty(message)) return;
#if UNITY_WEBGL && !UNITY_EDITOR
        if (nativeSocket >= 0) RWS_Send(nativeSocket, message);
#else
        SendManaged(message);
#endif
    }

    public void Disconnect()
    {
        isDestroying = true;
        DisconnectTransport(true);
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    public void RecoveredWsOnOpen(string unused)
    {
        connected = true;
        if (OnConnected != null) OnConnected();
    }
    public void RecoveredWsOnMessage(string message)
    {
        var callback = OnMessageReceived as Action<string>;
        if (callback != null) callback(message);
    }
    public void RecoveredWsOnClose(string unused) { HandleTransportClosed(); }
    public void RecoveredWsOnError(string error)
    {
        if (!string.IsNullOrEmpty(error)) Debug.LogWarning("Chat websocket: " + error);
        HandleTransportClosed();
    }
#else
    private async void ConnectManaged()
    {
        try
        {
            socketCancellation = new CancellationTokenSource();
            client = new ClientWebSocket();
            ws = client;
            await client.ConnectAsync(new Uri(url), socketCancellation.Token);
            if (isDestroying) { DisconnectTransport(false); return; }
            connected = client.State == WebSocketState.Open;
            if (connected && OnConnected != null) OnConnected();
            if (connected) _ = ReceiveManaged(socketCancellation.Token);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Chat websocket connect failed: " + e.Message);
            HandleTransportClosed();
        }
    }

    private async void SendManaged(string message)
    {
        try
        {
            if (client == null || client.State != WebSocketState.Open) return;
            byte[] data = Encoding.UTF8.GetBytes(message);
            await client.SendAsync(new ArraySegment<byte>(data), WebSocketMessageType.Text, true, socketCancellation.Token);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Chat websocket send failed: " + e.Message);
            HandleTransportClosed();
        }
    }

    private async Task ReceiveManaged(CancellationToken cancellationToken)
    {
        byte[] buffer = new byte[8192];
        try
        {
            while (!isDestroying && client != null && client.State == WebSocketState.Open)
            {
                using (var stream = new MemoryStream())
                {
                    WebSocketReceiveResult result;
                    do
                    {
                        result = await client.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);
                        if (result.MessageType == WebSocketMessageType.Close) { HandleTransportClosed(); return; }
                        stream.Write(buffer, 0, result.Count);
                    } while (!result.EndOfMessage);
                    if (result.MessageType == WebSocketMessageType.Text)
                    {
                        string message = Encoding.UTF8.GetString(stream.ToArray());
                        var callback = OnMessageReceived as Action<string>;
                        if (callback != null) callback(message);
                    }
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception e)
        {
            if (!isDestroying) Debug.LogWarning("Chat websocket receive failed: " + e.Message);
            HandleTransportClosed();
        }
    }
#endif

    private void DisconnectTransport(bool notify)
    {
        bool wasConnected = connected;
        connected = false;
#if UNITY_WEBGL && !UNITY_EDITOR
        if (nativeSocket >= 0) { RWS_Close(nativeSocket); nativeSocket = -1; }
#else
        if (socketCancellation != null) { socketCancellation.Cancel(); socketCancellation.Dispose(); socketCancellation = null; }
        if (client != null) { try { client.Abort(); client.Dispose(); } catch { } client = null; }
#endif
        ws = null;
        if (notify && wasConnected && OnDisconnected != null) OnDisconnected();
    }

    private void HandleTransportClosed()
    {
        bool wasConnected = connected;
        connected = false;
        if (wasConnected && OnDisconnected != null) OnDisconnected();
        if (!isDestroying && !reconnecting) StartCoroutine(ReconnectDelay());
    }

    private IEnumerator DispatchRoutine() { while (connected && !isDestroying) yield return null; }
    private IEnumerator ReconnectDelay()
    {
        reconnecting = true;
        yield return new WaitForSecondsRealtime(2f);
        reconnecting = false;
        if (!isDestroying && !string.IsNullOrEmpty(url)) Connect(url);
    }
    private void OnDestroy() { isDestroying = true; DisconnectTransport(true); }
}
