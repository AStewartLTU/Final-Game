
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameplaySceneName = "Beta";

    public void PlayGame()
    {
        Debug.Log("Play button clicked");
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Equinox Alpha...");
        Application.Quit();
    }
}
