using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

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

    [Header("Colour Selection")]
    public Color[] availableColours;
    private int selectedColourIndex = 0;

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

    public void SelectColour(int colourIndex)
    {
        selectedColourIndex = colourIndex;

        UpdatePreview();
    }
    void UpdatePreview()
    {
        for (int i = 0; i < bows.Length; i++)
        {
            bows[i].SetActive(i == selectedBow);
        }

        BowColourApplier colourApplier = 
            bows[selectedBow].GetComponent<BowColourApplier>();

        if (colourApplier != null)
        {
            colourApplier.ApplyColour(
                availableColours[selectedColourIndex]
            );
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
            BowSelectionData.player1BowColour =
                availableColours[selectedColourIndex];
            
            currentPlayer = 2;
            selectedBow = 0;

            UpdatePreview();
            UpdateUI();
        }
        else
        {
            BowSelectionData.player2Bow = selectedBow;
            BowSelectionData.player2BowColour =
                availableColours[selectedColourIndex];

            MultiplayerManager.ResetMatch();

            SceneManager.LoadScene(gameplaySceneName);
        }
    }
}
