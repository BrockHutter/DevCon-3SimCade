
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private float privateTimer = 120;

    public TMP_Text timerText;

    //Shopping cart UI text
    public TMP_Text cerealText;
    public TMP_Text milkText;
    public TMP_Text appleText;
    public TMP_Text chocolateText;

    //Defining counters
    public int CerealCount { get; private set; }
    public int MilkCount { get; private set; }
    public int AppleCount { get; private set; }
    public int ChocolateCount { get; private set; }

    //Shopping cart contents
    private HashSet<GameObject> itemsInCart = new HashSet<GameObject>();

    void Update()
    {
        privateTimer -= Time.deltaTime;

        UpdateTimer();
        GameOver();
        UpdateShoppingCart();
    }

    private void UpdateTimer()
    {
        timerText.text = $"Time: {Mathf.Max(0, privateTimer):F0}";
    }

    private void GameOver()
    {
        if (privateTimer <= 0)
        {
            SceneManager.LoadScene("GameOver");
        }
    }

    //Detect objects entering the cart
    private void OnTriggerEnter(Collider other)
    {
        GameObject item = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.gameObject;

        if (item.CompareTag("Cube") ||
            item.CompareTag("Pyramid") ||
            item.CompareTag("Sphere") ||
            item.CompareTag("Cylinder"))
        {
            if (itemsInCart.Add(item))
            {
                //Attach item to shopping cart
                item.transform.SetParent(transform);
                Rigidbody rb = item.GetComponent<Rigidbody>();

                if (rb != null)
                {
                    rb.velocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }

                Debug.Log(item.tag + " added to cart!");

                UpdateShoppingCart();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        GameObject item = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.gameObject;

        if (itemsInCart.Remove(item))
        {
            //Detach item from shopping cart
            item.transform.SetParent(null);

            Debug.Log(item.tag + " removed from cart!");

            UpdateShoppingCart();
        }
    }

    //Update shopping cart UI
    private void UpdateShoppingCart()
    {
        int cubes = 0;
        int pyramids = 0;
        int spheres = 0;
        int cylinders = 0;

        foreach (GameObject item in itemsInCart)
        {
            if (item == null)
                continue;

            if (item.CompareTag("Cube"))
                cubes++;

            else if (item.CompareTag("Pyramid"))
                pyramids++;

            else if (item.CompareTag("Sphere"))
                spheres++;

            else if (item.CompareTag("Cylinder"))
                cylinders++;
        }

        CerealCount = cubes;
        MilkCount = pyramids;
        AppleCount = spheres;
        ChocolateCount = cylinders;

        cerealText.text = "Cereal: " + cubes;
        milkText.text = "Milk: " + pyramids;
        appleText.text = "Apples: " + spheres;
        chocolateText.text = "Chocolate Bars: " + cylinders;
    }
}