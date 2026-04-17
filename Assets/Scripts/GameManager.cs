using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool isRunning = false;

    public WorkpieceSpawner spawner;

    private void Awake()
    {
        Instance = this;
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        isRunning = true;
        spawner.StartSpawning();
        Debug.Log("Game Started");
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        Debug.Log("Game Paused");
    }

    public void StopGame()
    {
        Time.timeScale = 0f;
        isRunning = false;
        spawner.StartSpawning();

        Debug.Log("Game Stopped");

        // Optional: reload scene if you want full reset
        // UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}