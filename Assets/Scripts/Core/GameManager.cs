using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private SceneNavigator sceneNavigator;

    private bool isGameEnded = false;

    public void HandleExitReached()
    {
        EndGame(true);
    }

    public void HandlePlayerCaught()
    {
        EndGame(false);
    }

    private void EndGame(bool victory)
    {
        if (isGameEnded) return;
        isGameEnded = true;

        if (sceneNavigator == null) return;

        if (victory)
        {
            sceneNavigator.LoadVictory();
        }
        else
        {
            sceneNavigator.LoadGameOver();
        }
    }
}
