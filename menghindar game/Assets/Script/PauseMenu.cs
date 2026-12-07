using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject container;       // root PausePanel
    public string mainMenuSceneName = "SampleScene"; // SEMENTARA; ganti "MainMenu" setelah §8
    public static bool isGameOver = false;
    private bool isPaused = false;

    void Awake()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        isPaused = false;
        if (container != null) container.SetActive(false);
    }

    void Update()
    {
        if (isGameOver) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeButton();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        if (container != null) container.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeButton()
    {
        isPaused = false;
        if (container != null) container.SetActive(false);
        Time.timeScale = 1f;
    }

   public void MainMenuButton()
    {
        Time.timeScale = 1f;
        if (SceneTransition.Instance != null) SceneTransition.Instance.LoadScene(mainMenuSceneName);
        else SceneManager.LoadScene(mainMenuSceneName);
    }

}