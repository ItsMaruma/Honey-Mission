using UnityEngine;

public enum PlayerDirection
{
    Left,
    Right,
}

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    private PlayerDirection currentDirection;

    public void SetDirection(PlayerDirection newDirection)
    {
        if (currentDirection == newDirection) return;

        currentDirection = newDirection;
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = currentDirection == PlayerDirection.Left;
        }
    }
}
