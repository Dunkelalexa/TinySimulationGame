using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance { get; private set; }       // singleton, shared with every script

    private void Awake()
    {
        Instance = this;
    }


    public void GameOver()                      // Launches the lose menu when the enemy wins
    {
        SceneManager.LoadScene("GameOverMenu");
    }

    public void WinGame()                       // Launches the win menu when the creature wins
    {
        SceneManager.LoadScene("WinMenu");
    }
}