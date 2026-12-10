using UnityEngine;

public class ShoppingCartMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float turnSpeed = 10f;
    public float followDistance = 2f;

    private Rigidbody rb;
    private Transform player;
    private bool isPushing = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (!isPushing || player == null)
            return;

        // Find the position in front of the player
        Vector3 targetPosition =
            player.position + player.forward * followDistance;

        // Keep the cart at its current height
        targetPosition.y = rb.position.y;

        // Move towards the target position
        Vector3 newPosition = Vector3.MoveTowards(
            rb.position,
            targetPosition,
            moveSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(newPosition);

        // Rotate the cart towards the player's direction
        Vector3 direction = player.forward;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            Quaternion newRotation = Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                turnSpeed * Time.fixedDeltaTime
            );

            rb.MoveRotation(newRotation);
        }
    }

    public void StartPushing(Transform playerTransform)
    {
        player = playerTransform;
        isPushing = true;
    }

    public void StopPushing()
    {
        isPushing = false;

        rb.velocity = new Vector3(
            0,
            rb.velocity.y,
            0
        );
    }
}