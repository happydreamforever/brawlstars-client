// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/AcountPanelController.cs
// Metadata type index: 6978, token: 0x020000DC

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class AcountPanelController : global::UnityEngine.MonoBehaviour
{
    public AcountPanelController instance; // field token 0x040006F1
    public UnityEngine.GameObject changeNamePanel; // field token 0x040006F2
    public UnityEngine.GameObject changeNameOffer; // field token 0x040006F3
    public UnityEngine.GameObject contentPanel; // field token 0x040006F4
    public UnityEngine.GameObject canvas; // field token 0x040006F5
    public TMPro.TextMeshProUGUI countGameTime; // field token 0x040006F6
    public TMPro.TextMeshProUGUI countWins3vs3; // field token 0x040006F7
    public TMPro.TextMeshProUGUI countTop1; // field token 0x040006F8
    public TMPro.TextMeshProUGUI countStarrDrops; // field token 0x040006F9
    public TMPro.TextMeshProUGUI countBoxes; // field token 0x040006FA
    public TMPro.TextMeshProUGUI countBlingBoxes; // field token 0x040006FB
    public TMPro.TextMeshProUGUI countBrawlers; // field token 0x040006FC
    public TMPro.TextMeshProUGUI countSkins; // field token 0x040006FD
    public TMPro.TextMeshProUGUI countIcons; // field token 0x040006FE
    public UnityEngine.GameObject errorMessage; // field token 0x040006FF
    public global::UnityEngine.UI.InputField inputField; // field token 0x04000700
    public global::UnityEngine.Events.UnityEvent close; // field token 0x04000701
    public UnityEngine.Color[] nameColors; // field token 0x04000702
    public UnityEngine.GameObject[] buttonsNameColorEnabled; // field token 0x04000703
    public Name[] names; // field token 0x04000704 // TypeTree recovered: Name
    public UnityEngine.Transform avatarsHolder; // field token 0x04000705
    public UnityEngine.UI.Image avatar; // field token 0x04000706
    public AvatarElementController avatarPrefab; // field token 0x04000707
    public UnityEngine.GameObject mainMenu; // field token 0x04000708
    public UnityEngine.GameObject inputFirstName; // field token 0x04000709
    public global::UnityEngine.UI.InputField inputFieldFirstName; // field token 0x0400070A
    public UnityEngine.GameObject errorMessageFirstName; // field token 0x0400070B

    private void Awake() {

        instance = this;

        RecoveredSaveRuntime.Initialize();

    }
    private void Start() {
        UpdateData();
        if (RecoveredSaveRuntime.NeedsInitialName) ShowFirstNamePanel();
        else
        {
            if (inputFirstName != null) inputFirstName.SetActive(false);
            if (mainMenu != null) mainMenu.SetActive(true);
        }
    }
    public void ShowFirstNamePanel() {
        if (inputFirstName != null) inputFirstName.SetActive(true);
        if (mainMenu != null) mainMenu.SetActive(false);
    }
    private void FixedUpdate() {
        if (canvas != null && canvas.activeInHierarchy && avatar != null && avatar.sprite == null) UpdateAvatars();
    }
    public void UpdateData() {
        RecoveredSaveRuntime.Initialize();
        var s = RecoveredSaveRuntime.Saves;
        if (countGameTime != null) countGameTime.text = GameTimePanelController.SetTimerText((long)Mathf.Max(0f, s.allGameTime));
        if (countWins3vs3 != null) countWins3vs3.text = s.countWins3vs3.ToString();
        if (countTop1 != null) countTop1.text = s.countTop1.ToString();
        if (countStarrDrops != null) countStarrDrops.text = s.countStarrDrops.ToString();
        if (countBoxes != null) countBoxes.text = s.countBoxes.ToString();
        if (countBlingBoxes != null) countBlingBoxes.text = s.countBlingBoxes.ToString();
        int brawlers = 0, icons = 0;
        if (s.unlockBrawlers != null) for (int i=0;i<s.unlockBrawlers.Length;i++) if (s.unlockBrawlers[i]) brawlers++;
        if (s.openedBrawlerAvatars != null) for (int i=0;i<s.openedBrawlerAvatars.Length;i++) if (s.openedBrawlerAvatars[i]) icons++;
        if (s.openedOtherAvatars != null) for (int i=0;i<s.openedOtherAvatars.Length;i++) if (s.openedOtherAvatars[i]) icons++;
        if (countBrawlers != null) countBrawlers.text = brawlers.ToString();
        if (countSkins != null) countSkins.text = s.countSkins.ToString();
        if (countIcons != null) countIcons.text = icons.ToString();
        UpdateNames();
        UpdateAvatars();
    }
    public void SetName() {
        string value = inputField != null ? (inputField.text ?? string.Empty).Trim() : string.Empty;
        bool valid = value.Length >= 1 && value.Length <= 20;
        if (errorMessage != null) errorMessage.SetActive(!valid);
        if (!valid) return;
        RecoveredSaveRuntime.Saves.name = value;
        RecoveredSaveRuntime.Save();
        UpdateNames();
        if (changeNamePanel != null) changeNamePanel.SetActive(false);
        if (close != null) close.Invoke();
    }
    public void SetFirstName() {
        string value = inputFieldFirstName != null ? (inputFieldFirstName.text ?? string.Empty).Trim() : string.Empty;
        bool valid = value.Length >= 1 && value.Length <= 20;
        if (errorMessageFirstName != null) errorMessageFirstName.SetActive(!valid);
        if (!valid) return;
        RecoveredSaveRuntime.Saves.name = value;
        RecoveredSaveRuntime.Save();
        if (inputFirstName != null) inputFirstName.SetActive(false);
        if (mainMenu != null) mainMenu.SetActive(true);
        UpdateNames();
    }
    public void UpdateNames() {
        RecoveredSaveRuntime.Initialize();
        string value = string.IsNullOrEmpty(RecoveredSaveRuntime.Saves.name) ? "Player" : RecoveredSaveRuntime.Saves.name;
        if (names != null) for (int i=0;i<names.Length;i++) if (names[i].name != null) names[i].name.text = value;
        SetColorName(RecoveredSaveRuntime.Saves.idColor);
    }
    public void SetColorName(int id) {
        int selected = Mathf.Clamp(id, 0, 11);
        RecoveredSaveRuntime.Saves.idColor = selected;
        Color c = nameColors != null && selected < nameColors.Length ? nameColors[selected] : GetRecoveredNameColor(selected);
        if (names != null) for (int i=0;i<names.Length;i++) if (names[i].name != null && names[i].colored) names[i].name.color = c;
        if (buttonsNameColorEnabled != null) for (int i=0;i<buttonsNameColorEnabled.Length;i++) if (buttonsNameColorEnabled[i] != null) buttonsNameColorEnabled[i].SetActive(i == selected);
        RecoveredSaveRuntime.Save();
    }
    public void GenerateAvatars() {
        if (avatarsHolder == null || avatarPrefab == null) return;
        for (int i=avatarsHolder.childCount-1;i>=0;i--) Destroy(avatarsHolder.GetChild(i).gameObject);
        var icons = UnityEngine.Object.FindFirstObjectByType<IconManager>();
        if (icons == null) return;
        icons.GetAvatarsFromConfig();
        int bCount = icons.brawlerAvatars != null ? icons.brawlerAvatars.Length : 0;
        int oCount = icons.achivableAvatars != null ? icons.achivableAvatars.Length : 0;
        for (int i=0;i<bCount;i++) Instantiate(avatarPrefab, avatarsHolder).UpdateAvatar(i, true);
        for (int i=0;i<oCount;i++) Instantiate(avatarPrefab, avatarsHolder).UpdateAvatar(i, false);
    }
    public void UpdateAvatars() {
        var icons = UnityEngine.Object.FindFirstObjectByType<IconManager>();
        if (icons != null && avatar != null) avatar.sprite = icons.GetIcon(RecoveredSaveRuntime.Saves.currentAvatar, RecoveredSaveRuntime.Saves.isBrawlerAvatar);
    }
    public void SetAvatar(int id, bool isBrawler) {
        RecoveredSaveRuntime.Saves.currentAvatar = Mathf.Max(0, id);
        RecoveredSaveRuntime.Saves.isBrawlerAvatar = isBrawler;
        RecoveredSaveRuntime.Save();
        UpdateAvatars();
    }
    public void CanvasChangeNameEnable() {
        if (changeNamePanel != null) changeNamePanel.SetActive(true);
        if (changeNameOffer != null) changeNameOffer.SetActive(false);
    }


    [System.Serializable]
    public struct Name
    {
        public bool colored;
        public TMPro.TextMeshProUGUI name;
    }
    private static Color GetRecoveredNameColor(int id)
    {
        switch (Mathf.Clamp(id,0,11))
        {
            case 1: return new Color(0.635294f,0.890196f,1f,1f);
            case 2: return new Color(0.298039f,0.858824f,0.635294f,1f);
            case 3: return new Color(0.984314f,0.580392f,0.149020f,1f);
            case 4: return new Color(0.968627f,0.458824f,0.364706f,1f);
            case 5: return new Color(0.941176f,0.337255f,0.215686f,1f);
            case 6: return new Color(0.976471f,0.788235f,0.031373f,1f);
            case 7: return new Color(0.996078f,0.807843f,0.537255f,1f);
            case 8: return new Color(0.662745f,0.886275f,0.196078f,1f);
            case 9: return new Color(0.101961f,0.643137f,0.949020f,1f);
            case 10:return new Color(1f,0.541176f,0.992157f,1f);
            case 11:return new Color(0.796078f,0.352941f,1f,1f);
            default:return Color.white;
        }
    }

}
