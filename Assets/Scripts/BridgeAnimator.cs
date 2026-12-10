using UnityEngine;
using System.Collections;

public class BridgeAnimator : MonoBehaviour
{
    public GameObject[] bridgePieces;
    public float revealDelay = 0.15f;

    private bool bridgeActivated = false;

    public void ActivateBridge()
    {
        if (bridgeActivated)
            return;

        bridgeActivated = true;

        StartCoroutine(RevealBridge());
    }

    IEnumerator RevealBridge()
    {
        foreach (GameObject piece in bridgePieces)
        {
            piece.SetActive(true);

            yield return new WaitForSeconds(revealDelay);
        }
    }
}
