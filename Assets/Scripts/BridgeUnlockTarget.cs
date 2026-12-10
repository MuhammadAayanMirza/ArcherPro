using Unity.VisualScripting;
using UnityEngine;

public class BridgeUnlockTarget : MonoBehaviour
{
    public BridgeAnimator bridgeAnimator;

    private bool hasBeenHit = false;

    public void Hit()
    {
        

        if (hasBeenHit)
            return;

        hasBeenHit = true;

        transform.root.gameObject.SetActive(false);

        
            bridgeAnimator.ActivateBridge();
        
    }
}
