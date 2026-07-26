using UnityEngine;

public class DamageBox : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.Instance.GameOver();
        }
        else if (collision.CompareTag("Bee Mini"))
        {
            Destroy(collision.gameObject);
        }
    }
}
