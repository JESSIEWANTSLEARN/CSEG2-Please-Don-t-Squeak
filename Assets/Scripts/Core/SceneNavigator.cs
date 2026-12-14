using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigator : MonoBehaviour
{
    private const string MainMenuSceneName = "MainMenuScene";
    private const string GameplaySceneName = "SampleScene";
    private const string VictorySceneName = "VictoryScene";
    private const string GameOverSceneName = "GameOverScene";

    public void LoadMainMenu() => LoadScene(MainMenuSceneName);
    public void LoadGameplay() => LoadScene(GameplaySceneName);
    public void LoadVictory() => LoadScene(VictorySceneName);
    public void LoadGameOver() => LoadScene(GameOverSceneName);

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit requested.");
    }

    private void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
