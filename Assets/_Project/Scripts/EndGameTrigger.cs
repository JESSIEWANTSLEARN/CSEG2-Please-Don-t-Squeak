using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameTrigger : MonoBehaviour
{
    public bool isExit = true; // Checked = VictoryScene, Unchecked = GameOverScene

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Time.timeScale = 1f;
        if (isExit)
        {
            SceneManager.LoadScene("VictoryScene");
        }
        else
        {
            SceneManager.LoadScene("GameOverScene");
        }
    }
}