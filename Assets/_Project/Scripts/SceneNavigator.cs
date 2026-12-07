using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigator : MonoBehaviour
{
    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }

    public void LoadGameplay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }

    public void LoadGameOver()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameOverScene");
    }

    public void LoadVictory()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("VictoryScene");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit requested (exits build; stops in Editor).");
    }
}