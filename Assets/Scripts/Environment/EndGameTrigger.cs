using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class EndGameTrigger : MonoBehaviour
{

    [SerializeField] private string playerTag = "Player";
    [SerializeField] private UnityEvent onPlayerEntered;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasTriggered) return;
        if (!collision.CompareTag(playerTag)) return;

        hasTriggered = true;
        if (onPlayerEntered != null)
        {
            onPlayerEntered.Invoke();
        }
    }

}
