// PHASE 9 compatibility shim for recovered Assembly-CSharp fields.
// The shipped player contains DOTween.dll, while no DOTween MonoBehaviour is serialized in the client bundle.
namespace DG.Tweening
{
    [System.Serializable]
    public class Tween
    {
        public bool active = true;
        public bool isPlaying = true;
        public virtual void Kill(bool complete = false) { active = false; isPlaying = false; }
        public virtual void Pause() { isPlaying = false; }
        public virtual void Play() { if (active) isPlaying = true; }
        public virtual void Restart(bool includeDelay = true) { active = true; isPlaying = true; }
        public virtual void Complete(bool withCallbacks = false) { isPlaying = false; }
    }
}
