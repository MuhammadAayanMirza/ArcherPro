using UnityEngine;
using System.Collections;

public class CameraKick : MonoBehaviour
{
    public float kickDistance = 0.08f;
    public float returnSpeed = 9f;

    private Vector3 originalPosition;
    private Coroutine kickCoroutine;

    void Start()
    {
        originalPosition = transform.localPosition;
    }

    public void Kick()
    {
        if (kickCoroutine != null)
        {
            StopCoroutine(kickCoroutine);
        }

        kickCoroutine = StartCoroutine(DoKick());
    }

    IEnumerator DoKick()
    {
        Vector3 kickPosition = originalPosition - Vector3.forward * kickDistance;

        transform.localPosition = kickPosition;

        while (Vector3.Distance(transform.localPosition, originalPosition) > 0.001f)
        {
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                originalPosition,
                returnSpeed * Time.deltaTime
            );
            yield return null;
        }

        transform.localPosition = originalPosition;
        kickCoroutine = null;
    }

}
