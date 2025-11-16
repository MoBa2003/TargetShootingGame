using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class GameOverManager : MonoBehaviour
{
    AudioSource audioSource;
    public TMP_Text Score_text;
    public void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        audioSource = GetComponent<AudioSource>();
        audioSource.PlayDelayed(0.1f);
        Score_text.text ="Score : "+ GameSession.Instance.score.ToString();
    }

    public void TryAgain()
    {
        SceneManager.LoadScene("Game_Scene");
        GameSession.Instance.score = 0;
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("Scenes/StartMenu_Scene");
    }
}
