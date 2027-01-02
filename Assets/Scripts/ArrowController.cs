using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using System.Runtime.InteropServices.WindowsRuntime;

public class ArrowController : MonoBehaviour
{
    public Rigidbody rb;
    public TrailRenderer airTrail;

    public bool hasHit = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        IgnoreOtherArrows();
    }

   public void Launch(float speed)
{
    rb.linearVelocity = transform.forward * speed;

    if (airTrail != null)
    {
        airTrail.Clear();
        airTrail.emitting = true;
        
    }
}

    void OnCollisionEnter(Collision collision)
    {
        if (hasHit)
            return;

        LogUnlock logUnlock = 
            collision.gameObject.GetComponent<LogUnlock>();

        if (logUnlock != null)
        {
            hasHit = true;

            if (airTrail != null)
                airTrail.emitting = false;

            StickArrow(collision);
            
            logUnlock.Hit();

            return;
        }

        if (collision.gameObject.CompareTag("BridgeTarget"))
        {
            hasHit = true;

            if (airTrail != null)
            {
                airTrail.emitting = false;
            } 

            StickArrow(collision);

            BridgeUnlockTarget bridgeTarget = collision.gameObject.GetComponent<BridgeUnlockTarget>();

            if (bridgeTarget != null)
            {
                bridgeTarget.Hit();
            }

            return;
        }

        else if (collision.gameObject.CompareTag("Target"))
        {
            hasHit = true;

            if (airTrail != null)
            {
                airTrail.emitting = false;
            }                       

            Debug.Log("TARGET HIT!");

            GameManager.Instance.RegisterTargetHit();

            if (MultiplayerManager.Instance != null)
            {
                MultiplayerManager.Instance.ShowTargetHit();
            }

            StickArrow(collision);

            if (ReplayCameraController.Instance != null)
            {
                ReplayCameraController.Instance.PlayReplay(
                    collision.contacts[0].point,
                    () =>
                    {
                        if (MultiplayerManager.Instance != null)
                        {
                            MultiplayerManager.Instance.SwitchTurn();
                        }
                    }
                );
            }
            else if (MultiplayerManager.Instance != null)
            {
                MultiplayerManager.Instance.SwitchTurn();
            }
            return;
        }

        else 
        {
            hasHit = true;

            if (airTrail != null)
            {
                airTrail.emitting = false;
            }

            StickArrow(collision);

            Debug.Log("Missed");

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    void StickArrow(Collision collision)
    {
        if (collision.gameObject.CompareTag("BridgeTarget") ||
            collision.gameObject.CompareTag("BridgeStand"))
        {
            hasHit = true;
            
            transform.SetParent(collision.transform, true);

            rb.isKinematic = false;
            rb.useGravity = true;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.WakeUp();

            return;
        }
        Vector3 impactPosition = transform.position;
        Quaternion impactRotation = transform.rotation;
        Vector3 originalScale = transform.lossyScale;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        transform.SetParent(null, true);

        transform.position = impactPosition;
        transform.rotation = impactRotation;
        transform.localScale = originalScale;
    }

    public void IgnoreCollisionWith(Collider otherCollider)
    {
        Collider arrowCollider = GetComponent<Collider>();

        Physics.IgnoreCollision(arrowCollider, otherCollider);
    }

    public void IgnoreOtherArrows()
    {
        Collider[] arrowColliders = GetComponentsInChildren<Collider>();

        ArrowController[] existingArrows = FindObjectsByType<ArrowController>();
        
        foreach (ArrowController otherArrow in existingArrows)
        {
            if (otherArrow == this)
                continue;

            Collider[] otherColliders = otherArrow.GetComponentsInChildren<Collider>();

            foreach (Collider arrowCollider in arrowColliders)
            {
                foreach (Collider otherCollider in otherColliders)
                {
                    Physics.IgnoreCollision(arrowCollider, otherCollider);
                }
            }
        }

}

void FixedUpdate()
    {
        if (hasHit)
            return;
        
        if (rb.linearVelocity.sqrMagnitude > 0.1f)
        {
            transform.rotation = Quaternion.LookRotation(rb.linearVelocity);
        }
    }

public void ReleaseFromDestroyedObject()
    {
        transform.SetParent(null, true);

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }



}
