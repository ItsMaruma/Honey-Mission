using UnityEngine;

public class BeeDeath : MonoBehaviour
{
    private bool isDead = false;

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        BeeData.Instance?.RemoveBee(gameObject);
        Destroy(gameObject);
    }
}
