using UnityEngine;

public class SpiderWeb : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Если в паутину попал миньон
        BeeDeath bee = collision.GetComponent<BeeDeath>();
        if (bee != null)
        {
            SoundManager.Instance?.PlayWebHit();
            bee.Die();
        }

        if (collision.CompareTag("Player") && !SceneTransition.IsTransitioning)
        {
            SoundManager.Instance?.PlayWebHit();
            GameManager.Instance?.GameOver();
        }
    }
}
