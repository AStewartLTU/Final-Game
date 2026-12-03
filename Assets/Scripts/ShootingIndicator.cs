using UnityEngine;

public class ShootingIndicator : MonoBehaviour
{
    public float distanceFromPlayer = 0.7f;

    private PlayerController playerController;

    void Start()
    {
        playerController = GetComponentInParent<PlayerController>();

        if (playerController == null)
        {
            Debug.LogError("PlayerController not found!");
        }
    }

    void Update()
    {
        if (playerController == null)
        {
            return;
        }

        Vector2 direction = playerController.FacingDirection;

        if (direction == Vector2.zero)
        {
            direction = Vector2.down;
        }

        
        transform.localPosition = direction * distanceFromPlayer;

        
        transform.up = direction;
    }
}