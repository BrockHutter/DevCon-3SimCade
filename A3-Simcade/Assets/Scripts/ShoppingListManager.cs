using TMPro;
using UnityEngine;

public class ShoppingListManager : MonoBehaviour
{
    public GameManager gameManager;

    public TMP_Text shoppingListText;
    public TMP_Text completionText;

    //Required shopping items
    private int requiredCereal;
    private int requiredMilk;
    private int requiredApples;
    private int requiredChocolate;

    void Start()
    {
        GenerateShoppingList();
        UpdateShoppingList();
    }

    void Update()
    {
        UpdateShoppingList();
    }

    //Generate randomized shopping requirements
    void GenerateShoppingList()
    {
        requiredCereal = Random.Range(1, 3);
        requiredMilk = Random.Range(1, 3);
        requiredApples = Random.Range(1, 3);
        requiredChocolate = Random.Range(1, 3);
    }

    //Update the shopping list UI
    void UpdateShoppingList()
    {
        bool cubesDone = gameManager.CerealCount >= requiredCereal;
        bool pyramidsDone = gameManager.MilkCount >= requiredMilk;
        bool spheresDone = gameManager.AppleCount >= requiredApples;
        bool cylindersDone = gameManager.ChocolateCount >= requiredChocolate;

        shoppingListText.text =
            "SHOPPING LIST:\n\n" +

            "Cereal boxes: " + gameManager.CerealCount + "/" + requiredCereal +
            (cubesDone ? " [X]" : " [ ]") + "\n\n" +

            "Milk cartons: " + gameManager.MilkCount + "/" + requiredMilk +
            (pyramidsDone ? " [X]" : " [ ]") + "\n\n" +

            "Apples: " + gameManager.AppleCount + "/" + requiredApples +
            (spheresDone ? " [X]" : " [ ]") + "\n\n" +

            "Chocolate bars: " + gameManager.ChocolateCount + "/" + requiredChocolate +
            (cylindersDone ? " [X]" : " [ ]");

        //Is shopping list complete?
        if (cubesDone && pyramidsDone && spheresDone && cylindersDone)
        {
            completionText.text = "GET TO THE CASH REGISTER!";
        }
        else
        {
            completionText.text = "";
        }
    }

    public bool IsShoppingListComplete
    {
        get
        {
            return gameManager.CerealCount >= requiredCereal &&
                   gameManager.MilkCount >= requiredMilk &&
                   gameManager.AppleCount >= requiredApples &&
                   gameManager.ChocolateCount >= requiredChocolate;
        }
    }
}