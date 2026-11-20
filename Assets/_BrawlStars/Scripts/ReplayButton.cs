// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/ReplayButton.cs
// Metadata type index: 7045, token: 0x02000121

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class ReplayButton : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.Canvas pauseCanvas; // field token 0x040009AD

    public void Replay() {

        Time.timeScale=1f;var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(scene.IsValid())UnityEngine.SceneManagement.SceneManager.LoadScene(scene.name);

    }
    public void Pause() {
        Time.timeScale=0f;if(pauseCanvas!=null)pauseCanvas.enabled=true;
    }
    public void Resume() {
        Time.timeScale=1f;if(pauseCanvas!=null)pauseCanvas.enabled=false;
    }

}
