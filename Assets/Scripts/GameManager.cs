using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int attempts = 0;
    public bool targetHit = false;

    public TMP_Text attemptsText;

    [Header("Game Settings")]

    public bool allowShootingAfterTargetHit = false;

    void Start()
    {
        UpdateAttemptsText();
    }
    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            RemoveAllArrows();
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            ResetAttempts();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            ReturnToHome();
        }
    }

    public void RemoveAllArrows()
    {
        ArrowController[] arrows = FindObjectsByType<ArrowController>();

        foreach (ArrowController arrow in arrows)
        {
            Destroy(arrow.gameObject);
        }

        Debug.Log("All Arrows Gone!!!!");
    }

    public void ResetDisplayedAttempts()
    {
        attempts = 0;
        UpdateAttemptsText();
    }
    
    void ResetAttempts()
    {
        attempts = 0;
        targetHit = false;

        UpdateAttemptsText();

        Debug.Log("Attempts Reset!");
    }

    public void ReturnToHome()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        UnityEngine.SceneManagement.SceneManager.LoadScene("TitleScreen");

    }
    public void RegisterAttempt()
    {
        if (targetHit)
            return;

        attempts++;

        UpdateAttemptsText();
        Debug.Log("Attempts: " + attempts);
    }

    public void RegisterTargetHit()
    {
        if (targetHit)
            return;

        targetHit = true;

        Debug.Log("Target Completed!");
        Debug.Log("Total Attempts:" + attempts);
    }

    void UpdateAttemptsText()
    {
        attemptsText.text = attempts.ToString();
    }
}
