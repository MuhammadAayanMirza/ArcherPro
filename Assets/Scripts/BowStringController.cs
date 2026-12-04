using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
public class BowStringController : MonoBehaviour
{
    public float maxPullDistance = 0.4f;

    public float releaseSpeed = 12f;

    private float currentDrawAmount = 0f;

    private Coroutine releaseCoroutine;

    private LineRenderer lineRenderer;

    private Vector3 topPosition;
    private Vector3 midPosition;
    private Vector3 bottomPosition;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        topPosition = lineRenderer.GetPosition(0);
        midPosition = lineRenderer.GetPosition(1);
        bottomPosition = lineRenderer.GetPosition(2);
    }

    public void SetDrawAmount(float amount)
    {
        if (releaseCoroutine != null)
        {
            StopCoroutine(releaseCoroutine);
            releaseCoroutine = null;
        }
        
        currentDrawAmount = Mathf.Clamp01(amount);
        UpdateStringPosition();
    }

    public void ReleaseString()
    {
        if(releaseCoroutine != null)
        {
            StopCoroutine(releaseCoroutine);
        }

        releaseCoroutine = StartCoroutine(SnapBack());
    }

    IEnumerator SnapBack()
    {
        while (currentDrawAmount > 0.001f)
        {
            currentDrawAmount = Mathf.MoveTowards(
                currentDrawAmount,
                0f,
                releaseSpeed * Time.deltaTime
            );

            UpdateStringPosition();

            yield return null;
        }

         currentDrawAmount = 0f;
         UpdateStringPosition();

        releaseCoroutine = null;
    }
    void UpdateStringPosition()
    {
        Vector3 pulledPosition = midPosition +
            Vector3.up * (maxPullDistance * currentDrawAmount);

        lineRenderer.SetPosition(0, topPosition);
        lineRenderer.SetPosition(1, pulledPosition);
        lineRenderer.SetPosition(2, bottomPosition);
    }




}
