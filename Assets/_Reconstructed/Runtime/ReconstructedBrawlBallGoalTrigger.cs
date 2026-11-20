// RECONSTRUCTED PHASE-7
// Goal colliders are scene-owned BoxColliders referenced explicitly by BrawlBallController as
// enemyGate/friendGate. The recovered scene has no separate MonoBehaviour on those gate objects.
using UnityEngine;

public sealed class ReconstructedBrawlBallGoalTrigger : MonoBehaviour
{
    public bool enemyGate;

    private void OnTriggerEnter(Collider other)
    {
        if (other == null) return;
        BallController ball = other.GetComponentInParent<BallController>();
        if (ball == null || ball.scored) return;
        ball.Goal(ball.lastThrower, enemyGate);
    }
}
