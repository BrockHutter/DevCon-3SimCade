using UnityEngine;

public class CartInteraction : MonoBehaviour
{
    public float interactionRange = 3f;

    private ShoppingCartMovement currentCart;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (currentCart != null)
            {
                currentCart.StopPushing();
                currentCart = null;
            }
            else
            {
                TryPushCart();
            }
        }
    }

    void TryPushCart()
    {
        RaycastHit hit;

        if (Physics.Raycast(
            transform.position,
            transform.forward,
            out hit,
            interactionRange))
        {
            ShoppingCartMovement cart =
                hit.collider.GetComponentInParent<ShoppingCartMovement>();

            if (cart != null)
            {
                currentCart = cart;
                currentCart.StartPushing(transform);
            }
        }
    }
}