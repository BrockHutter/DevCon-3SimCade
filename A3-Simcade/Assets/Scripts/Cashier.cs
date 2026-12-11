using UnityEngine;
using UnityEngine.SceneManagement;

public class Cashier : MonoBehaviour
{
    public ShoppingListManager shoppingListManager;

    private bool hasWon = false;

    private void OnTriggerEnter(Collider other)
    {
        //Check if object that is entering is shopping cart
        ShoppingCartMovement cart =
            other.GetComponentInParent<ShoppingCartMovement>();

        if (cart != null)
        {
            // Check if shopping list is complete
            if (shoppingListManager.IsShoppingListComplete && !hasWon)
            {
                hasWon = true;

                //Show mouse cursor
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                //Load Win scene
                SceneManager.LoadScene("YouWin");
            }
            else
            {
            }
        }
    }
}