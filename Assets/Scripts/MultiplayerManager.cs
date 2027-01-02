using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class MultiplayerManager : MonoBehaviour
{
    public static MultiplayerManager Instance;
    private static int savedPlayer1Attempts = 0;
    private static int savedPlayer2Attempts = 0;
    private static int savedCurrentPlayer = 1;

    private static int savedPlayer1Bow = 0;
    private static int savedPlayer2Bow = 0;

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

    public GameObject[] availableBows;

    

    void Awake()
    {
        Instance = this;

        currentPlayer = savedCurrentPlayer;
        Player1Attempts = savedPlayer1Attempts;
        Player2Attempts = savedPlayer2Attempts;

        UpdateTurnText();

        ActivatePlayerBow();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            ReturnToHome();
        }
    }

    public void ActivatePlayerBow()
    {
        int selectedBow = currentPlayer == 1
            ? BowSelectionData.player1Bow
            : BowSelectionData.player2Bow;
        
        for (int i = 0; i < availableBows.Length; i++)
        {
            availableBows[i].SetActive(i == selectedBow);
        }

        Color selectedColour = currentPlayer == 1
            ? BowSelectionData.player1BowColour
            : BowSelectionData.player2BowColour;

            BowColourApplier colourApplier = 
                availableBows[selectedBow].GetComponent<BowColourApplier>();

        if (colourApplier != null)
        {
            colourApplier.ApplyColour(selectedColour);
        }
    }

    public static void SaveBowSelection(int player, int bowIndex)
    {
        if (player == 1)
            savedPlayer1Bow = bowIndex;
        else
            savedPlayer2Bow = bowIndex;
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
            savedPlayer1Attempts = Player1Attempts;
        }
        else
        {
            Player2Attempts++;
            savedPlayer2Attempts = Player2Attempts;
        }
    }

    public void SwitchTurn()
    {
        if (currentPlayer == 1)
        {
            savedPlayer1Attempts = Player1Attempts;
            savedCurrentPlayer = 2;
            
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }
        else
        {
            savedPlayer2Attempts = Player2Attempts;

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
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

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

    public static void ResetMatch()
    {
        savedPlayer1Attempts = 0;
        savedPlayer2Attempts = 0;
        savedCurrentPlayer = 1;
    }

    public void ReturnToHome()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        UnityEngine.SceneManagement.SceneManager.LoadScene("TitleScreen");

    }

    
}
