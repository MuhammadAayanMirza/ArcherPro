using UnityEngine;

public class LogUnlock : MonoBehaviour
{
    public Collider logCollider;

    private bool hasBeenHit = false;

    public void Hit()
    {
        if (hasBeenHit)
            return;

        hasBeenHit = true;


        if (logCollider != null)
        logCollider.enabled = true;
    } 
}
