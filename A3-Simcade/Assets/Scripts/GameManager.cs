using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private float privateTimer = 60;
    public TMP_Text timerText;

    // Update is called once per frame
    void Update()
    {
        privateTimer -= Time.deltaTime;
        UpdateTimer();
        GameOver();
    }

    private void UpdateTimer()
    {
        timerText.text = $"Time: {privateTimer}";
    }
    private void GameOver()
    {
        if (privateTimer == 0) 
        {
            SceneManager.LoadScene("GameOver");
        }
    }

}
