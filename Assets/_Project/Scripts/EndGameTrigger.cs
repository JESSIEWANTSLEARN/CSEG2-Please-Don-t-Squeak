using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameTrigger : MonoBehaviour
{
    public bool isExit = true; // Check = Win (Exit), Uncheck = Defeat (Anomaly)

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (isExit)
        {
            Debug.Log("VICTORY! Escaped the hypermarket before 6:00 AM!");
        }
        else
        {
            Debug.Log("GAME OVER! Caught by an anomaly!");
        }

        // Restarts the current scene so you can immediately play again
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}