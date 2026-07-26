using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishColider : MonoBehaviour
{
    private Collider2D finishCollider;

    private void Awake()
    {
        finishCollider = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && collision.CompareTag("Bee Minii"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
