using UnityEngine;
using System.Collections;

public class Instructions : MonoBehaviour
{
    public GameObject instructionsPanel;
    public float displayTime = 4f;

    void Start()
    {
        instructionsPanel.SetActive(true);
        StartCoroutine(HideInstructionsPanel());
    }

    IEnumerator HideInstructionsPanel()
    {
        yield return new WaitForSeconds(displayTime);
        instructionsPanel.SetActive(false);
    }
}
