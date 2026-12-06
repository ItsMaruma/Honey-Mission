using UnityEngine;

public class BeeAnimations : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Vector3 lastPosition;

    private void Start()
    {
        lastPosition = transform.position;
    }

    private void Update()
    {
        if (Time.deltaTime <= 0f || spriteRenderer == null) return;

        Vector3 velocity = (transform.position - lastPosition) / Time.deltaTime;
        lastPosition = transform.position;

        if (Mathf.Abs(velocity.x) > 0.05f)
        {
            spriteRenderer.flipX = velocity.x < 0;
        }
    }
}
