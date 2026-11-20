// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Prefabs/Promocode/PromoCodeManager.cs
// Metadata type index: 6791, token: 0x02000020

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;

public partial class PromoCodeManager : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.UI.InputField promoInputField; // field token 0x040000D4
    public UnityEngine.GameObject promoPopup; // field token 0x040000D5
    public UnityEngine.GameObject errorPlayerIdRequired; // field token 0x040000D6
    public UnityEngine.GameObject errorPromoCodeRequired; // field token 0x040000D7
    public UnityEngine.GameObject errorInvalidPromoCode; // field token 0x040000D8
    public UnityEngine.GameObject errorPromoNotActive; // field token 0x040000D9
    public UnityEngine.GameObject errorPromoNotStarted; // field token 0x040000DA
    public UnityEngine.GameObject errorPromoExpired; // field token 0x040000DB
    public UnityEngine.GameObject errorPromoLimitReached; // field token 0x040000DC
    public UnityEngine.GameObject errorAlreadyUsed; // field token 0x040000DD
    public UnityEngine.GameObject errorNetwork; // field token 0x040000DE
    public UnityEngine.GameObject errorUnknown; // field token 0x040000DF
    public UnityEngine.GameObject successMessage; // field token 0x040000E0
    public global::TMPro.TMP_Text statusText; // field token 0x040000E1
    public UnityEngine.GameObject checkingIndicator; // field token 0x040000E2
    public UnityEngine.Transform rewardParent; // field token 0x040000E3
    public UnityEngine.GameObject rewardCardPrefab; // field token 0x040000E4
    public UnityEngine.GameObject rewardOverlay; // field token 0x040000E5
    public string API_URL; // field token 0x040000E6
    public string GAME_KEY; // field token 0x040000E7
    public bool isWaitingForRewardClick; // field token 0x040000E8
    public string ERROR_PLAYER_ID_REQUIRED; // field token 0x040000E9
    public string ERROR_PROMO_CODE_REQUIRED; // field token 0x040000EA
    public string ERROR_INVALID_PROMO_CODE; // field token 0x040000EB
    public string ERROR_PROMO_NOT_ACTIVE; // field token 0x040000EC
    public string ERROR_PROMO_NOT_STARTED; // field token 0x040000ED
    public string ERROR_PROMO_EXPIRED; // field token 0x040000EE
    public string ERROR_PROMO_LIMIT_REACHED; // field token 0x040000EF
    public string ERROR_ALREADY_USED; // field token 0x040000F0
    public string ERROR_NETWORK; // field token 0x040000F1
    public string ERROR_UNKNOWN; // field token 0x040000F2
    public string SUCCESS_CODE; // field token 0x040000F3

    public void RedeemPromo() {
        HideAllMessages();
        string code=promoInputField!=null?(promoInputField.text??string.Empty).Trim():string.Empty;
        if(string.IsNullOrEmpty(code)){ShowErrorByCode(string.IsNullOrEmpty(ERROR_PROMO_CODE_REQUIRED)?"ERROR_PROMO_CODE_REQUIRED":ERROR_PROMO_CODE_REQUIRED);return;}
        SetCheckingState(true);
        SendRedeemRequest(code);
    }
    private object SendRedeemRequest(string code) {
        return StartCoroutine(SendRedeemRequestRoutine(code));
    }
    private IEnumerator SendRedeemRequestRoutine(string code)
    {
        string baseUrl = string.IsNullOrEmpty(API_URL) ? "https://brawl.dengame.ru/promo" : API_URL.TrimEnd('/');
        string gameKey = string.IsNullOrEmpty(GAME_KEY) ? "2090-d117-e482-7924" : GAME_KEY;
        var body = new PromoRequestPayload { promoCode = code, playerId = YG.RecoveredPlatformRuntime.PlayerId, gameKey = gameKey };
        byte[] payload = Encoding.UTF8.GetBytes(JsonUtility.ToJson(body));
        using (var request = new UnityWebRequest(baseUrl + "/redeem-promo", "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(payload);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            yield return request.SendWebRequest();
            SetCheckingState(false);
            if (request.result != UnityWebRequest.Result.Success)
            {
                ShowErrorByCode(string.IsNullOrEmpty(ERROR_NETWORK) ? "ERROR_NETWORK" : ERROR_NETWORK);
                yield break;
            }
            PromoResponse response = null;
            try { response = JsonUtility.FromJson<PromoResponse>(request.downloadHandler.text); }
            catch (Exception e) { Debug.LogWarning("Promo response parse failed: " + e.Message); }
            if (response == null)
            {
                ShowErrorByCode(string.IsNullOrEmpty(ERROR_UNKNOWN) ? "ERROR_UNKNOWN" : ERROR_UNKNOWN);
                yield break;
            }
            if (!response.success)
            {
                ShowErrorByCode(string.IsNullOrEmpty(response.errorCode) ? (string.IsNullOrEmpty(ERROR_UNKNOWN) ? "ERROR_UNKNOWN" : ERROR_UNKNOWN) : response.errorCode);
                yield break;
            }
            ApplyReward(response.reward);
            RecoveredSaveRuntime.Initialize();
            var used = new List<string>(RecoveredSaveRuntime.Saves.usedPromocodes ?? Array.Empty<string>());
            if (!used.Contains(code)) used.Add(code);
            RecoveredSaveRuntime.Saves.usedPromocodes = used.ToArray();
            RecoveredSaveRuntime.Save();
        }
    }

    private void ApplyReward(Reward reward) {
        if(reward==null)return;if(reward.coins>0)RecoveredRewardRuntime.Grant(BoxController.TypeReward.Coins,reward.coins);if(reward.crystals>0)RecoveredRewardRuntime.Grant(BoxController.TypeReward.Gems,reward.crystals);if(reward.unlockedAvatars!=null){var s=RecoveredSaveRuntime.Saves;for(int i=0;i<reward.unlockedAvatars.Length;i++){int id=reward.unlockedAvatars[i];if(s.openedOtherAvatars!=null&&id>=0&&id<s.openedOtherAvatars.Length)s.openedOtherAvatars[id]=true;}RecoveredSaveRuntime.Save();}ShowSuccess();
    }
    private void ShowErrorByCode(string errorCode) {
        HideAllMessages();string c=errorCode??string.Empty;GameObject target=c==ERROR_PLAYER_ID_REQUIRED?errorPlayerIdRequired:c==ERROR_PROMO_CODE_REQUIRED?errorPromoCodeRequired:c==ERROR_INVALID_PROMO_CODE?errorInvalidPromoCode:c==ERROR_PROMO_NOT_ACTIVE?errorPromoNotActive:c==ERROR_PROMO_NOT_STARTED?errorPromoNotStarted:c==ERROR_PROMO_EXPIRED?errorPromoExpired:c==ERROR_PROMO_LIMIT_REACHED?errorPromoLimitReached:c==ERROR_ALREADY_USED?errorAlreadyUsed:c==ERROR_NETWORK||c=="ERROR_NETWORK"?errorNetwork:errorUnknown;if(target!=null)target.SetActive(true);if(statusText!=null)statusText.text=c;
    }
    private void ShowSuccess() {
        HideAllMessages();if(successMessage!=null)successMessage.SetActive(true);if(statusText!=null)statusText.text=string.IsNullOrEmpty(SUCCESS_CODE)?"SUCCESS":SUCCESS_CODE;
    }
    private void HideAllMessages() {
        GameObject[] all={errorPlayerIdRequired,errorPromoCodeRequired,errorInvalidPromoCode,errorPromoNotActive,errorPromoNotStarted,errorPromoExpired,errorPromoLimitReached,errorAlreadyUsed,errorNetwork,errorUnknown,successMessage};for(int i=0;i<all.Length;i++)if(all[i]!=null)all[i].SetActive(false);
    }
    private void SetCheckingState(bool isChecking) {
        if(checkingIndicator!=null)checkingIndicator.SetActive(isChecking);if(promoInputField!=null)promoInputField.interactable=!isChecking;
    }
    private void ShowSingleRewardCard() {
        if(rewardOverlay!=null)rewardOverlay.SetActive(true);
    }
    private global::System.Collections.IEnumerator WaitForClickAndClose(global::UnityEngine.GameObject cardObj, global::UnityEngine.CanvasGroup canvasGroup) {
        isWaitingForRewardClick=true;while(isWaitingForRewardClick&&!Input.GetMouseButtonDown(0))yield return null;isWaitingForRewardClick=false;if(cardObj!=null)Destroy(cardObj);if(rewardOverlay!=null)rewardOverlay.SetActive(false);
    }

    [Serializable]
    private class PromoRequestPayload
    {
        public string promoCode;
        public string playerId;
        public string gameKey;
    }

}
