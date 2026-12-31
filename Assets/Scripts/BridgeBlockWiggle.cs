using UnityEngine;

public class BridgeBlockWiggle : MonoBehaviour
{
    public float wiggleDistance = 0.15f;
    public float wiggleSpeed = 0.8f;

    private Vector3 startingPosition;
    private float randomOffset;

    void Start()
    {
        startingPosition = transform.localPosition;
        randomOffset = Random.Range(0f, Mathf.PI* 2f);
    }

    void Update()
    {
        float movement = Mathf.Sin(
            Time.time * wiggleSpeed + randomOffset
        ) * wiggleDistance;

        transform.localPosition = startingPosition + 
            new Vector3(0f, 0f, movement);
    }
}
