using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishCollider : MonoBehaviour
{
    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered || SceneTransition.IsTransitioning || !collision.CompareTag("Player")) return;

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            triggered = true;
            SoundManager.Instance?.PlayWin();
            SceneTransition.LoadScene(nextIndex, 0.28f, 0.35f);
        }
    }
}
