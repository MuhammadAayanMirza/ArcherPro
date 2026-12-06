using UnityEngine;
using TMPro;

public class MultiplayerManager : MonoBehaviour
{
    public static MultiplayerManager Instance;
    public int currentPlayer = 1;

    public int Player1Attempts = 0;
    public int Player2Attempts = 0;

    public bool roundFinished = false;

    public TMP_Text TurnText;

    void Awake()
    {
        Instance = this;
        UpdateTurnText();
    }
    public void RegisterAttempts()
    {
        if (currentPlayer == 1)
        {
            Player1Attempts++;
        }
        else
        {
            Player2Attempts++;
        }
    }

    public void SwitchTurn()
    {
        if (currentPlayer == 1)
        {
            currentPlayer = 2;
            
            GameManager.Instance.targetHit = false;
            GameManager.Instance.RemoveAllArrows();
            GameManager.Instance.ResetDisplayedAttempts();

            UpdateTurnText();

            Debug.Log("Player 2's Turn");
        }
        else
        {
            roundFinished = true;
            UpdateTurnText();
            Debug.Log("Game Over!!");
        }
    }

    void UpdateTurnText()
    {
        if (roundFinished)
        {
            TurnText.text = "Round finished!";
        }
        else
        {
            TurnText.text = "PLAYER " + currentPlayer + "'S TURN";
        }
    }

}
