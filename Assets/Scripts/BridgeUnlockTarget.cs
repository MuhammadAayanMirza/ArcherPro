using Unity.VisualScripting;
using UnityEngine;

public class BridgeUnlockTarget : MonoBehaviour
{
    public BridgeAnimator bridgeAnimator;
    public GameObject targetParent;

    private bool hasBeenHit = false;

    public void Hit()
    {
        if (hasBeenHit)
            return;

        if (targetParent == null)
        {
            Debug.LogError(
                "BridgeUnlockTarget: Target Parent is not assigned!",
                this
            );
            return;
        }

        if (bridgeAnimator == null)
        {
            Debug.LogError(
                "BridgeUnlockTarget: Bridge Animator is not assigned!",
                this
            );
            return;
        }

        hasBeenHit = true;

        ArrowController[] arrows =
            targetParent.GetComponentsInChildren<ArrowController>(true);

        foreach (ArrowController arrow in arrows)
        {
            arrow.ReleaseFromDestroyedObject();
        }

        targetParent.SetActive(false);

        
            bridgeAnimator.ActivateBridge();
        
    }
}
