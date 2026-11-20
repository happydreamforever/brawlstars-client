// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Prefabs/Chat/ChatController.cs
// Metadata type index: 6774, token: 0x02000010

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class ChatController : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.UI.Button openChatButton; // field token 0x0400008F
    public global::UnityEngine.UI.Button closeChatButton; // field token 0x04000090
    public UnityEngine.GameObject chatPanel; // field token 0x04000091
    public global::UnityEngine.UI.InputField messageInput; // field token 0x04000092
    public global::UnityEngine.UI.Button sendButton; // field token 0x04000093
    public UnityEngine.Transform messagesContainer; // field token 0x04000094
    public global::TMPro.TMP_Text onlineCountText; // field token 0x04000095
    public UnityEngine.GameObject messagePrefab; // field token 0x04000096
    public UnityEngine.GameObject myMessagePrefab; // field token 0x04000097
    public global::UnityEngine.TextAsset bannedWordsFile; // field token 0x04000098
    public ChatSocketClient chatClient; // field token 0x04000099
    public bool isOpen; // field token 0x0400009A
    public bool historyLoaded; // field token 0x0400009B
    public object bannedWords; // field token 0x0400009C
    public object bannedWordPatterns; // field token 0x0400009D

    private void Awake() {

        LoadBannedWords();if(chatPanel!=null)chatPanel.SetActive(false);if(openChatButton!=null)openChatButton.onClick.AddListener(OpenChat);if(closeChatButton!=null)closeChatButton.onClick.AddListener(CloseChat);if(sendButton!=null)sendButton.onClick.AddListener(Send);

    }
    private void Start() {
        if(chatClient!=null){chatClient.add_OnConnected(OnChatConnected);chatClient.add_OnDisconnected(OnChatDisconnected);chatClient.add_OnMessageReceived((Action<string>)OnMessageReceived);chatClient.Connect("wss://brawl.dengame.ru/?chat=1&playerId="+Uri.EscapeDataString(YG.RecoveredPlatformRuntime.PlayerId));}
    }
    private void Update() {
        if(isOpen&&messageInput!=null&&Input.GetKeyDown(KeyCode.Return))Send();
    }
    private void LoadBannedWords() {
        var set=new HashSet<string>(StringComparer.OrdinalIgnoreCase);if(bannedWordsFile!=null&&!string.IsNullOrEmpty(bannedWordsFile.text)){var lines=bannedWordsFile.text.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries);for(int i=0;i<lines.Length;i++){string w=lines[i].Trim();if(w.Length>0)set.Add(w);}}bannedWords=set;
    }
    private string FilterBannedWords(string text) {
        if(string.IsNullOrEmpty(text))return string.Empty;var set=bannedWords as HashSet<string>;if(set==null||set.Count==0)return text;string result=text;foreach(string word in set){int start=0;while(start<result.Length){int idx=result.IndexOf(word,start,StringComparison.OrdinalIgnoreCase);if(idx<0)break;result=result.Substring(0,idx)+new string('*',word.Length)+result.Substring(idx+word.Length);start=idx+word.Length;}}return result;
    }
    private void OpenChat() {
        isOpen=true;if(chatPanel!=null)chatPanel.SetActive(true);if(messageInput!=null)messageInput.ActivateInputField();
    }
    private void CloseChat() {
        isOpen=false;if(chatPanel!=null)chatPanel.SetActive(false);
    }
    private void OnChatConnected() {
        UpdateOnlineCount(1);
    }
    private void OnChatDisconnected() {
        UpdateOnlineCount(0);
    }
    private void OnMessageReceived(string json) {
        if(string.IsNullOrEmpty(json))return;try{var msg=JsonUtility.FromJson<Game.Chat.ServerChatMessage>(json);if(msg!=null)ShowMessage(msg);}catch(Exception e){Debug.LogWarning(e.Message);}
    }
    private void Send() {
        if(messageInput==null||chatClient==null)return;string text=FilterBannedWords((messageInput.text??string.Empty).Trim());if(text.Length==0)return;chatClient.Send(JsonUtility.ToJson(new SendMessageData{type="message",text=text}));messageInput.text=string.Empty;messageInput.ActivateInputField();
    }
    private void ShowMessage(global::Game.Chat.ServerChatMessage serverMsg) {
        if(serverMsg==null||messagesContainer==null)return;bool mine=serverMsg.playerId==YG.RecoveredPlatformRuntime.PlayerId||serverMsg.playerName==RecoveredSaveRuntime.Saves.name;GameObject prefab=mine&&myMessagePrefab!=null?myMessagePrefab:messagePrefab;if(prefab==null)return;var go=Instantiate(prefab,messagesContainer);var ui=go.GetComponent<ChatMessageUI>();if(ui!=null)ui.Setup(serverMsg.playerName,serverMsg.text,serverMsg.cups,serverMsg.avatarId,serverMsg.avatarBrawler);ScrollToBottom();
    }
    private void UpdateOnlineCount(int count) {
        if(onlineCountText!=null)onlineCountText.text=Mathf.Max(0,count).ToString();
    }
    private void ClearMessages() {
        if(messagesContainer==null)return;for(int i=messagesContainer.childCount-1;i>=0;i--)Destroy(messagesContainer.GetChild(i).gameObject);
    }
    private void ScrollToBottom() {
        Canvas.ForceUpdateCanvases();if(messagesContainer!=null){var rt=messagesContainer as RectTransform;if(rt!=null){var p=rt.anchoredPosition;p.y=Mathf.Max(0f,rt.rect.height);rt.anchoredPosition=p;}}
    }
    private void OnDestroy() {
        if(openChatButton!=null)openChatButton.onClick.RemoveListener(OpenChat);if(closeChatButton!=null)closeChatButton.onClick.RemoveListener(CloseChat);if(sendButton!=null)sendButton.onClick.RemoveListener(Send);if(chatClient!=null){chatClient.remove_OnConnected(OnChatConnected);chatClient.remove_OnDisconnected(OnChatDisconnected);chatClient.remove_OnMessageReceived((Action<string>)OnMessageReceived);chatClient.Disconnect();}
    }

    public class SendMessageData
    {
        public string type;
        public string text;
    }

    public class HistoryWrapper
    {
        public object messages;
    }
}
