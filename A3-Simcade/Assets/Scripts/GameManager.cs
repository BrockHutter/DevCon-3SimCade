using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private float privateTimer = 0;
    public TMP_Text timerText;

    // Update is called once per frame
    void Update()
    {
        privateTimer += Time.deltaTime;
        UpdateTimer();
        GameOver();
    }

    private void UpdateTimer()
    {
        int min = Mathf.FloorToInt(privateTimer / 60);
        int sec = Mathf.FloorToInt(privateTimer % 60);
        int mil = Mathf.FloorToInt(privateTimer * 100) % 100;
        timerText.text = "Time: " + min + ":" + sec + "." + mil;
    }
    private void GameOver()
    {
        if (privateTimer == 60) 
        {
            SceneManager.LoadScene("GameOver");
        }
    }

}
