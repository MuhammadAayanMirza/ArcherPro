using UnityEngine;
using TMPro;
using System.Collections;

public class MultiplayerManager : MonoBehaviour
{
    public static MultiplayerManager Instance;
    public int currentPlayer = 1;

    public int Player1Attempts = 0;
    public int Player2Attempts = 0;

    public bool roundFinished = false;

    public TMP_Text TurnText;
    public GameObject TargetHitText;
    public GameObject RoundOverCanvas;
    public TMP_Text RoundWinnerText;
    public TMP_Text Player1FinalAttempts;
    public TMP_Text Player2FinalAttempts;

    

    void Awake()
    {
        Instance = this;
        UpdateTurnText();
    }

    public void ShowTargetHit()
    {
        TargetHitText.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(HideTargetHit());
    }

    IEnumerator HideTargetHit()
    {
        yield return new WaitForSeconds(1f);
        TargetHitText.SetActive(false);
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
            ShowRoundWinner();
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

    void ShowRoundWinner()
    {
        RoundOverCanvas.SetActive(true);

        if (Player1Attempts < Player2Attempts)
        {
            RoundWinnerText.text = "Player 1 Won!";
        }
        else if (Player2Attempts < Player1Attempts)
        {
            RoundWinnerText.text = "Player 2 Won!";
        }
        else
        {
            RoundWinnerText.text = "It's A Draw!";
        }

        Player1FinalAttempts.text = Player1Attempts.ToString();
        Player2FinalAttempts.text = Player2Attempts.ToString();
    }
}
