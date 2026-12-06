using UnityEngine;
using System.Collections;
using System;

public class ReplayCameraController : MonoBehaviour
{
    public static ReplayCameraController Instance;

    public Camera gameplayCamera;
    public Camera replayCamera;

    public Transform angle1;
    public Transform angle2;

    private bool turnOverShown = false;



    public float zoomFOV = 35f;
    public float shotDuration = 1.3f;
    public float transitionDuration = 0.5f;


    [Header("Hide this UI")]

    public GameObject drawStrengthText;
    public GameObject drawStrengthBG;

    public GameObject drawBar;
    public GameObject drawBarBG;

    [Header("Show this UI afterwards")]

    public GameObject TurnOverCanvas;


    void Awake()
    {
        Instance = this;
    }

    public void PlayReplay(Vector3 impactPosition, Action onComplete)
    {
        StartCoroutine(Replay(impactPosition, onComplete));
    }

    IEnumerator Replay(Vector3 impactPosition, Action onComplete)
    {
        Vector3 startPosition = gameplayCamera.transform.position;
        Quaternion startRotation = gameplayCamera.transform.rotation;

        Vector3 firstPosition = angle1.position;
        Quaternion firstRotation = Quaternion.LookRotation(
            impactPosition - firstPosition
        );

        Vector3 secondPosition = angle2.position;
        Quaternion secondRotation = Quaternion.LookRotation(
            impactPosition - secondPosition
        );

        gameplayCamera.enabled = false;
        replayCamera.enabled = true;

        drawStrengthText.SetActive(false);
        drawStrengthBG.SetActive(false);
        drawBar.SetActive(false);
        drawBarBG.SetActive(false);

        replayCamera.fieldOfView = zoomFOV;

        replayCamera.transform.SetPositionAndRotation(
            startPosition,
            startRotation
        );

        yield return MoveCamera(
            startPosition,
            startRotation,
            firstPosition,
            firstRotation
        );

        yield return new WaitForSeconds(shotDuration);

        yield return MoveCamera(
            firstPosition,
            firstRotation,
            secondPosition,
            secondRotation
        );

        yield return new WaitForSeconds(shotDuration);

        replayCamera.enabled = false;
        gameplayCamera.enabled = true;

        drawStrengthText.SetActive(true);
        drawStrengthBG.SetActive(true);
        drawBar.SetActive(true);
        drawBarBG.SetActive(true);

        if (!turnOverShown)
        {
        TurnOverCanvas.SetActive(true);
        StartCoroutine(TurnOverCanvasDisplayTime());

            turnOverShown = true;
        }

        onComplete?.Invoke();
        

    }

    IEnumerator MoveCamera(
        Vector3 startPos,
        Quaternion startRot,
        Vector3 endPos,
        Quaternion endRot
    )
    {
        float elapsed = 0f;

        while ( elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / transitionDuration);

            t = Mathf.SmoothStep(0f, 1f, t);

            replayCamera.transform.position = 
                Vector3.Lerp(startPos, endPos, t);

            replayCamera.transform.rotation = 
                Quaternion.Slerp(startRot, endRot, t);

            yield return null;

        }
    }

    IEnumerator TurnOverCanvasDisplayTime()
    {
        yield return new WaitForSeconds(1.2f);
        TurnOverCanvas.SetActive(false);
    }





}
