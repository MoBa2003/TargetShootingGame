using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStartManager : MonoBehaviour
{
    private GameUIManager gameuimanager;
    
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void Quit()
    {
        Application.Quit();
    }

    public void Start_Game()
    {
        SceneManager.LoadScene("Game_Scene");
        GameSession.Instance.score = 0;
    }
}
