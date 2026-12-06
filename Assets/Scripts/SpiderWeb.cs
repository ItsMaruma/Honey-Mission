using UnityEngine;

public class SpiderWeb : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Если в паутину попал миньон
        BeeDeath bee = collision.GetComponent<BeeDeath>();
        if (bee != null)
        {
            bee.Die();
        }

        if (collision.CompareTag("Player"))
        {
            GameManager.Instance?.GameOver();
        }
    }
}