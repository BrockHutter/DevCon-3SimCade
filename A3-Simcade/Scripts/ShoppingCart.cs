using System.Collections.Generic;
using UnityEngine;

public class ShoppingCart : MonoBehaviour
{
    //Keeping track of objects inside the cart
    private HashSet<GameObject> itemsInCart = new HashSet<GameObject>();

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Cube") ||
            other.CompareTag("Pyramid") ||
            other.CompareTag("Sphere") ||
            other.CompareTag("Cylinder"))
        {
            if (itemsInCart.Add(other.gameObject))
            {
                Debug.Log(other.tag + " added to cart!");

                CheckCart();
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (itemsInCart.Remove(other.gameObject))
        {
            Debug.Log(other.tag + " removed from cart!");

            CheckCart();
        }
    }

    void CheckCart()
    {
        int cubes = 0;
        int pyramids = 0;
        int spheres = 0;
        int cylinders = 0;

        foreach (GameObject item in itemsInCart)
        {
            if (item.CompareTag("Cube"))
                cubes++;

            if (item.CompareTag("Pyramid"))
                pyramids++;

            if (item.CompareTag("Sphere"))
                spheres++;

            if (item.CompareTag("Cylinder"))
                cylinders++;
        }

        Debug.Log("Shopping Cart Contents:");
        Debug.Log("Cubes: " + cubes);
        Debug.Log("Pyramids: " + pyramids);
        Debug.Log("Spheres: " + spheres);
        Debug.Log("Cylinders: " + cylinders);
    }
}