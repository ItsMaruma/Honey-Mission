using UnityEngine;

public class BeeAnimations : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Vector3 lastPosition;

    private void Start()
    {
        lastPosition = transform.position;
    }

    private void Update()
    {
        // Считаем, куда и как быстро сдвинулся миньон за этот кадр
        Vector3 velocity = (transform.position - lastPosition) / Time.deltaTime;
        lastPosition = transform.position;

        // Поворачиваем спрайт туда, куда летит миньон по оси X
        if (Mathf.Abs(velocity.x) > 0.05f && spriteRenderer != null)
        {
            spriteRenderer.flipX = velocity.x < 0;
        }
    }
}