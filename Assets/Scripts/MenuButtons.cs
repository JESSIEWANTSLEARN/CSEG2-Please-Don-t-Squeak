using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public void PlayGame()
    {
        Debug.Log("Play Game");
        SceneManager.LoadScene("TestMapScene");
    }

    public void GoToMainMenu()
    {
        Debug.Log("Go To Main Menu");
        SceneManager.LoadScene("StartingScene");
    }

    public void GoToSettings()
    {
        Debug.Log("Go To Settings");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
    }
}
