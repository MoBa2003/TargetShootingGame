using UnityEngine;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance;

    public int score = 0;
    public float Total_time = 60f;
   
    void Awake()
    {
       
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Total_time = 60f;
            score = 0;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
