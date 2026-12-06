using UnityEngine;
using System.Collections;
using System;
using Unity.VisualScripting;
using Unity.Hierarchy.Editor;

public class ReplayCameraController : MonoBehaviour
{
    public static ReplayCameraController Instance;

    public Camera gameplayCamera;
    public Camera replayCamera;

    public Transform angle1;
    public Transform angle2;



    public float zoomFOV = 35f;
    public float shotDuration = 1.3f;
    public float transitionDuration = 0.5f;


    [Header("Hide this UI")]

    public GameObject drawStrengthText;
    public GameObject drawStrengthBG;

    public GameObject drawBar;
    public GameObject drawBarBG;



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
        float originalFOV = replayCamera.fieldOfView;

        gameplayCamera.enabled = false;
        replayCamera.enabled = true;

        drawStrengthText.SetActive(false);
        drawStrengthBG.SetActive(false);
        drawBar.SetActive(false);
        drawBarBG.SetActive(false);

        replayCamera.fieldOfView = zoomFOV;

        replayCamera.transform.SetPositionAndRotation(
            angle1.position,
            Quaternion.LookRotation(impactPosition - angle1.position)
        );

        yield return new WaitForSeconds(shotDuration);

        Vector3 startPosition = angle1.position;
        Vector3 endPosition = angle2.position;

        Quaternion startRotation = Quaternion.LookRotation(
            impactPosition - startPosition
        );

        Quaternion endRotation = Quaternion.LookRotation(
            impactPosition - endPosition
        );

        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / transitionDuration);

            replayCamera.transform.position = 
                Vector3.Lerp(startPosition, endPosition, t);

            replayCamera.transform.rotation =
                Quaternion.Slerp(startRotation, endRotation, t);

            yield return null;
        }

        yield return new WaitForSeconds(shotDuration);

        replayCamera.fieldOfView = originalFOV;

        replayCamera.enabled = false;
        gameplayCamera.enabled = true;

        drawStrengthText.SetActive(true);
        drawStrengthBG.SetActive(true);
        drawBar.SetActive(true);
        drawBarBG.SetActive(true);

        onComplete?.Invoke();


    }



}
