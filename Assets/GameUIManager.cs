using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUIManager : MonoBehaviour
{
    public TMP_Text timeText;
    public TMP_Text hitText;
    public float currentTime;
    
   
    void Start()
    {
        currentTime = GameSession.Instance.Total_time;
        UpdateUI();
    }
    void Update()
    {
        if (currentTime > 0f)
        {
            currentTime -= Time.deltaTime;
            if (currentTime < 0f) currentTime = 0f;
            UpdateUI();
        }
        if (currentTime ==0f)
        {
            SceneManager.LoadScene("GameOver_Scene");
        }
    }
    void UpdateUI()
    {
        if (timeText != null)
            timeText.text = "Time : " + Mathf.CeilToInt(currentTime);
        if (hitText != null)
            hitText.text = "Hit : " + GameSession.Instance.score;
    }
    public void AddHit()
    {
        GameSession.Instance.score++;
        UpdateUI();
    }
}
