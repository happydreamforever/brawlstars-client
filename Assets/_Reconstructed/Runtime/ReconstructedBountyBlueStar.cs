// RECONSTRUCTED PHASE-7
// MapBuilder owns a scene-recovered blueStarBounty prefab and BountyController exposes SetBlueStar(bool enemy).
using UnityEngine;

public sealed class ReconstructedBountyBlueStar : MonoBehaviour
{
    private bool collected;
    private void OnEnable() { collected = false; }
    private void OnTriggerEnter(Collider other)
    {
        if (collected || other == null || BountyController.Instance == null) return;
        PersonController person = other.GetComponentInParent<PersonController>();
        if (person == null || person.death) return;
        collected = true;
        BountyController.Instance.SetBlueStar(ReconstructedModeRuntime.IsEnemyTeam(person));
        gameObject.SetActive(false);
    }
}
