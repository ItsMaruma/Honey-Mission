using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    private PlayerState currentState;
    private PlayerDirection currentDirection;

    public void SetPlayerState(PlayerState newState)
    {
        if (currentState != newState)
        {
            currentState = newState;
            UpdateAnimation();
        }
    }

    public void SetDirection(PlayerDirection newDirection)
    {
        if (currentDirection != newDirection)
        {
            currentDirection = newDirection;
            PlayerDirectionRotate(currentDirection);
        }
    }

    private void UpdateAnimation()
    {
        switch (currentState)
        {
            case PlayerState.Idle:
                animator.SetInteger("state", 0);
                break;
        }
    }

    private void PlayerDirectionRotate(PlayerDirection dir)
    {
        spriteRenderer.flipX = (dir == PlayerDirection.Left);
    }
}