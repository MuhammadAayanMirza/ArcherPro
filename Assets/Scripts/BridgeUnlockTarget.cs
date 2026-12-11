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
