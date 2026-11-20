// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/GameplayManager.cs
// Metadata type index: 6899, token: 0x0200008B

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class GameplayManager : global::UnityEngine.MonoBehaviour
{
    public static GameplayManager Instance; // field token 0x0400042A
    public StartDescription[] startCanvases; // field token 0x0400042B // TypeTree recovered: StartDescription
    public UnityEngine.GameObject brawlLogoCanvas; // field token 0x0400042C
    public UnityEngine.GameObject ruLogo; // field token 0x0400042D
    public UnityEngine.GameObject enLogo; // field token 0x0400042E
    public UnityEngine.GameObject inputCanvas; // field token 0x0400042F
    public UnityEngine.GameObject gameplayCanvas; // field token 0x04000430
    public UnityEngine.GameObject endCanvas; // field token 0x04000431
    public UnityEngine.GameObject fadeCanvas; // field token 0x04000432
    public Unity.Cinemachine.CinemachineCamera camStart; // field token 0x04000433
    public Unity.Cinemachine.CinemachineCamera camStartBigMap; // field token 0x04000434
    public Unity.Cinemachine.CinemachineCamera camGameplay; // field token 0x04000435
    public Unity.Cinemachine.CinemachineFollow camGameplayFollow; // field token 0x04000436
    public Unity.Cinemachine.CinemachineCamera camEnd; // field token 0x04000437
    public TMPro.TextMeshProUGUI loseTitle; // field token 0x04000438
    public TMPro.TextMeshProUGUI winTitle; // field token 0x04000439
    public Unity.Cinemachine.CinemachineCamera nowCamera; // field token 0x0400043A
    public object startPositions; // field token 0x0400043B
    public object materials; // field token 0x0400043C
    public bool startRound; // field token 0x0400043D
    public bool endGame; // field token 0x0400043E
    public int cups; // field token 0x0400043F
    public int xp; // field token 0x04000440
    public UnityEngine.GameObject winShine; // field token 0x04000441
    public UnityEngine.GameObject winState; // field token 0x04000442
    public UnityEngine.GameObject loseState; // field token 0x04000443
    public TMPro.TextMeshProUGUI cupsText; // field token 0x04000444
    public UnityEngine.GameObject xpPanel; // field token 0x04000445
    public TMPro.TextMeshProUGUI xpText; // field token 0x04000446
    public UnityEngine.GameObject playAgainButton; // field token 0x04000447
    public UnityEngine.GameObject exitButton; // field token 0x04000448
    public UnityEngine.GameObject questHolder; // field token 0x04000449
    public QuestPanel[] questPanels; // field token 0x0400044A
    public object quests; // field token 0x0400044B
    public object dailyQuests; // field token 0x0400044C
    public object specialQuests; // field token 0x0400044D
    public object seasonQuests; // field token 0x0400044E
    public UnityEngine.GameObject previousButton; // field token 0x0400044F
    public UnityEngine.GameObject nextButton; // field token 0x04000450
    public TMPro.TextMeshProUGUI progressText; // field token 0x04000451
    public TMPro.TextMeshProUGUI questsProgressedText; // field token 0x04000452
    public TMPro.TextMeshProUGUI questsCompletedText; // field token 0x04000453
    public int stage; // field token 0x04000454
    public KnockoutController knockout; // field token 0x04000455
    public GemGrabController gemGrab; // field token 0x04000456
    public WipeoutController wipeout; // field token 0x04000457
    public ShowdownController showdown; // field token 0x04000458
    public HeistController heist; // field token 0x04000459
    public HotZoneController hotZone; // field token 0x0400045A
    public BrawlBallController brawlBall; // field token 0x0400045B
    public BountyController bountyController; // field token 0x0400045C
    public UnityEngine.GameObject winStreak; // field token 0x0400045D
    public TMPro.TextMeshProUGUI winStreakText; // field token 0x0400045E
    public TMPro.TextMeshProUGUI cupsWinStreakText; // field token 0x0400045F
    public UnityEngine.GameObject horGamePopUp; // field token 0x04000460
    public AddressableSceneLoader addressableGameplaySceneLoader; // field token 0x04000461
    public AddressableSceneLoader addressableMenuSceneLoader; // field token 0x04000462
    public CratePowerup enemySafe; // field token 0x04000463
    public CratePowerup friendSafe; // field token 0x04000464

    private float startupRealtime;

    private void Awake()
    {
        Instance = this;
        startupRealtime = Time.realtimeSinceStartup;
        startRound = false;
        endGame = false;
        // Phase-6 bootstrap owns mode selection; keep every recovered mode controller dormant
        // until ConfigureMode is called so eight timers do not start in parallel.
        ConfigureMode(GameMode.Any);
    }
    public void CloseHorPopup() { if (horGamePopUp != null) horGamePopUp.SetActive(false); }
    private void Start()
    {
        RecoveredSaveRuntime.Initialize();
        ConfigureMode(RecoveredSaveRuntime.Saves.selectedGameMode);
        if (endCanvas != null) endCanvas.SetActive(false);
        if (gameplayCanvas != null) gameplayCanvas.SetActive(true);
        if (inputCanvas != null) inputCanvas.SetActive(false);
        startRound = false;
        StartCoroutine(StartMatchSequence());
    }

    private IEnumerator StartMatchSequence()
    {
        // Give MapBuilder and recovered player/bot prefabs one frame to materialize before
        // the fixed overview camera is shown.
        yield return null;
        if (MapBuilder.Instance != null && string.IsNullOrEmpty(MapBuilder.Instance.CurrentMapName))
            MapBuilder.Instance.BuildSelectedMap();

        bool bigMap = MapBuilder.Instance != null &&
                      (MapBuilder.Instance.weightField >= 50 || MapBuilder.Instance.lengthField >= 50);
        var introCamera = bigMap && camStartBigMap != null ? camStartBigMap : camStart;
        SetCameraPriority(camGameplay, 1);
        SetCameraPriority(camEnd, 0);
        SetCameraPriority(camStart, ReferenceEquals(introCamera, camStart) ? 100 : 0);
        SetCameraPriority(camStartBigMap, ReferenceEquals(introCamera, camStartBigMap) ? 100 : 0);
        nowCamera = introCamera != null ? introCamera : camGameplay;

        if (brawlLogoCanvas != null) brawlLogoCanvas.SetActive(false);
        SetStartCanvasesVisible(true);
        AudioController.PlayBackgroundMusic(AudioController.BackgroundMusic.Gameplay);
        AudioController.PlaySound(AudioController.Sounds.startGameplay);
        yield return new WaitForSecondsRealtime(1.1f);

        if (ruLogo != null) ruLogo.SetActive(false);
        if (enLogo != null) enLogo.SetActive(true);
        if (brawlLogoCanvas != null) brawlLogoCanvas.SetActive(true);
        AudioController.PlaySound(AudioController.Sounds.startRound);
        yield return new WaitForSecondsRealtime(1.05f);

        if (brawlLogoCanvas != null) brawlLogoCanvas.SetActive(false);
        SetStartCanvasesVisible(false);
        EnsureGameplayCamera();
    }

    private void LateUpdate()
    {
        // A recovered intro animation or disabled canvas must never leave the match on
        // the overview camera forever.  Four realtime seconds preserves the intro and
        // then repairs a stalled transition.
        if (!endGame && !startRound && Time.realtimeSinceStartup - startupRealtime > 4f)
            EnsureGameplayCamera();
        else if (startRound && camGameplay != null && PlayerController.Instance != null)
        {
            if (camGameplay.Follow != PlayerController.Instance.transform)
                camGameplay.Follow = PlayerController.Instance.transform;
            SetCameraPriority(camGameplay, 100);
        }
    }

    public void EnsureGameplayCamera()
    {
        if (camGameplay != null && PlayerController.Instance != null)
            camGameplay.Follow = PlayerController.Instance.transform;
        SetCameraPriority(camStart, 0);
        SetCameraPriority(camStartBigMap, 0);
        SetCameraPriority(camEnd, 0);
        SetCameraPriority(camGameplay, 100);
        nowCamera = camGameplay;
        if (brawlLogoCanvas != null) brawlLogoCanvas.SetActive(false);
        SetStartCanvasesVisible(false);
        if (inputCanvas != null) inputCanvas.SetActive(true);
        startRound = true;
    }

    private void SetStartCanvasesVisible(bool visible)
    {
        if (startCanvases == null) return;
        for (int i = 0; i < startCanvases.Length; i++)
            if (startCanvases[i].canvas != null)
                startCanvases[i].canvas.SetActive(visible && startCanvases[i].mode == ActiveMode);
    }

    private static void SetCameraPriority(Unity.Cinemachine.CinemachineCamera camera, int priority)
    {
        if (camera != null) camera.Priority = priority;
    }
    public void EndGame()
    {
        if (endGame) return;
        endGame = true;
        startRound = false;
        if (PlayersHolder.Instance != null) PlayersHolder.Instance.SetAllPlayersStop();
        if (inputCanvas != null) inputCanvas.SetActive(false);
        if (gameplayCanvas != null) gameplayCanvas.SetActive(false);
        if (endCanvas != null) endCanvas.SetActive(true);
        if (camEnd != null) nowCamera = camEnd;
    }
    private void SetXP(int current)
    {
        xp = Mathf.Max(0, current);
        if (xpText != null) xpText.text = xp.ToString();
    }
    public void Win(int place)
    {
        if (winState != null) winState.SetActive(true);
        if (loseState != null) loseState.SetActive(false);
        if (winTitle != null) winTitle.gameObject.SetActive(true);
        EndGame();
    }
    public void Lose(int place)
    {
        if (winState != null) winState.SetActive(false);
        if (loseState != null) loseState.SetActive(true);
        if (loseTitle != null) loseTitle.gameObject.SetActive(true);
        EndGame();
    }
    public void GoToMenu()
    {
        if (addressableMenuSceneLoader != null) addressableMenuSceneLoader.LoadScene();
    }
    public void PlayAgain()
    {
        if (addressableGameplaySceneLoader != null) addressableGameplaySceneLoader.LoadScene();
    }
    public void BrawlersPodiumToDefault() { var podiums=FindObjectsByType<BrawlerPodium>(FindObjectsSortMode.None);for(int i=0;i<podiums.Length;i++)if(podiums[i]!=null)podiums[i].LoadCurrentBrawler(); }
    public void NextQuests() { stage++; SetQuests(stage); }
    public void PreviousQuests() { stage=Mathf.Max(0,stage-1); SetQuests(stage); }
    private void SetActiveQuests() { SetQuests(stage); }
    private void SetQuests(int value) { stage=Mathf.Max(0,value); if(progressText!=null)progressText.text=(stage+1).ToString(); }
    private void ClearQuestProgresses() { RecoveredSaveRuntime.Saves.playAgainPressed=false; RecoveredSaveRuntime.Save(); }
    private void CheckPlayAgainQuest() { RecoveredQuestRuntime.Progress(QuestType.PlayAgain,1f); RecoveredSaveRuntime.Saves.playAgainPressed=true; RecoveredSaveRuntime.Save(); }
    private void SetWinQuest() { RecoveredQuestRuntime.Progress(QuestType.Win,1f); }

    // Reconstructed orchestration helper. The original mode-selection body was IL2CPP-only;
    // this uses the recovered scene references/startCanvases without inventing asset names.
    public GameMode ActiveMode { get; private set; }

    public void ConfigureMode(GameMode mode)
    {
        ActiveMode = mode;
        if (startCanvases != null)
        {
            for (int i = 0; i < startCanvases.Length; i++)
                if (startCanvases[i].canvas != null)
                    startCanvases[i].canvas.SetActive(startCanvases[i].mode == mode);
        }
        SetControllerActive(knockout, mode == GameMode.Knockout);
        SetControllerActive(gemGrab, mode == GameMode.GemGrab);
        SetControllerActive(wipeout, mode == GameMode.Wipeout);
        SetControllerActive(showdown, mode == GameMode.Showdown);
        SetControllerActive(heist, mode == GameMode.Heist);
        SetControllerActive(hotZone, mode == GameMode.HotZone);
        SetControllerActive(brawlBall, mode == GameMode.BrawlBall);
        SetControllerActive(bountyController, mode == GameMode.Bounty);
    }

    private static void SetControllerActive(Component component, bool active)
    {
        if (component != null) component.gameObject.SetActive(active);
    }

    [System.Serializable]
    public struct StartDescription
    {
        public GameMode mode;
        public UnityEngine.GameObject canvas;
    }
}
