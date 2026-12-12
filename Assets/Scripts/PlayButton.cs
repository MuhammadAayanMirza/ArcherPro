using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayButton : MonoBehaviour
{
    public void PlayGame()
    {
        MultiplayerManager.ResetMatch();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Practise()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Practise");
    }

    public void TitleScreen()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("TitleScreen");
    }
}
