using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class BowSelectionManager : MonoBehaviour
{
    [Header("Bow Preview")]
    public GameObject[] bows;

    [Header("UI")]
    public TMP_Text playerText;
    public TMP_Text bottomButtonText;

    [Header("GamePlay")]
    public string gameplaySceneName = "Map 1";

    private int currentPlayer = 1;
    private int selectedBow = 0;

    void Start()
    {
        UpdatePreview();
        UpdateUI();
    }

    public void NextBow()
    {
        selectedBow++;

        if (selectedBow >= bows.Length)
            selectedBow = 0;

        UpdatePreview();
        UpdateUI();
    }

    public void PreviousBow()
    {
        selectedBow--;

        if (selectedBow < 0)
            selectedBow = bows.Length - 1;

        UpdatePreview();
        UpdateUI();
    }

    void UpdatePreview()
    {
        for (int i = 0; i < bows.Length; i++)
        {
            bows[i].SetActive(i == selectedBow);
        }
    }

    void UpdateUI()
    {
        playerText.text = "PLAYER " + currentPlayer;

        if (currentPlayer == 1)
            bottomButtonText.text = "NEXT";
        else
            bottomButtonText.text = "PLAY";
    }

    public void BottomButton()
    {
        if (currentPlayer == 1)
        {
            BowSelectionData.player1Bow = selectedBow;

            currentPlayer = 2;
            selectedBow = 0;

            UpdatePreview();
            UpdateUI();
        }
        else
        {
            BowSelectionData.player2Bow = selectedBow;

            MultiplayerManager.ResetMatch();

            SceneManager.LoadScene(gameplaySceneName);
        }
    }
}
