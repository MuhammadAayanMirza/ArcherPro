using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int attempts = 0;
    public bool targetHit = false;

    [Header("Game Settings")]

    public bool allowShootingAfterTargetHit = false;

    void Awake()
    {
        Instance = this;
    }

    public void RegisterAttempt()
    {
        if (targetHit)
            return;

        attempts++;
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
}
