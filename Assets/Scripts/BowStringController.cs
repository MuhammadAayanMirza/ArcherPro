using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BowStringController : MonoBehaviour
{
    public float maxPullDistance = 0.4f;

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

    void Update()
    {
        float testAmount = Mathf.PingPong(Time.time, 1f);
        SetDrawAmount(testAmount);
    }

    public void SetDrawAmount(float amount)
    {
        amount = Mathf.Clamp01(amount);

        Vector3 pulledPosition = midPosition + 
                Vector3.down * (maxPullDistance * amount);

        lineRenderer.SetPosition(0, topPosition);
        lineRenderer.SetPosition(1, pulledPosition);
        lineRenderer.SetPosition(2, bottomPosition);
    }




}
