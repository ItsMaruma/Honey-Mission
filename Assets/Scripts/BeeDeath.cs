using UnityEngine;

public class BeeDeath : MonoBehaviour
{
    private bool isDead = false;

    public void Die()
    {
        if (!isDead)
        {
            isDead = true;

            BeeData.Instance.activeSwarm.Remove(gameObject);
            BeeData.Instance.swarmCount--;

            Destroy(gameObject); // Уничтожаем объект пчелы
        }
    }
}
