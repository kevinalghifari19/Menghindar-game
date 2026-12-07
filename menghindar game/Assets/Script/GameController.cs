using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public PlayerController playerController;
    public GameObject gameOverPanel;   // root GameOverPanel
    public TMP_Text timerText;         // HUD "00:00"
    public TMP_Text finalTimeText;     // angka "00:00" di panel
    public float deathDelay = 0.9f;
    public string mainMenuSceneName = "SampleScene"; // ganti "MainMenu" setelah §8

    private float timer;
    private bool isGameRunning = true;

    void Start()
    {
        Time.timeScale = 1f;
        PauseMenu.isGameOver = false;
        timer = 0f;
        isGameRunning = true;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (playerController != null) playerController.playerDied += WhenPlayerDies;
        if (timerText != null) timerText.text = FormatTime(0f);
    }

    void Update()
    {
        if (!isGameRunning) return;
        timer += Time.deltaTime;
        if (timerText != null) timerText.text = FormatTime(timer);
    }

    // Format 00:00 (menit:detik), tanpa teks tambahan
    string FormatTime(float t)
    {
        int total = Mathf.FloorToInt(t);
        return string.Format("{0:00}:{1:00}", total / 60, total % 60);
    }

    void WhenPlayerDies()
    {
        if (!isGameRunning) return;
        isGameRunning = false;
        PauseMenu.isGameOver = true;
        if (finalTimeText != null) finalTimeText.text = FormatTime(timer);
        StartCoroutine(ShowGameOver());
    }

    IEnumerator ShowGameOver()
    {
        yield return new WaitForSecondsRealtime(deathDelay);
        Time.timeScale = 0f;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void RetryClicked()
    {
        Time.timeScale = 1f;
        string target = SceneManager.GetActiveScene().name;
        if (SceneTransition.Instance != null) SceneTransition.Instance.LoadScene(target);
        else SceneManager.LoadScene(target);
    }

    public void MainMenuClicked()
    {
        Time.timeScale = 1f;
        if (SceneTransition.Instance != null) SceneTransition.Instance.LoadScene(mainMenuSceneName);
        else SceneManager.LoadScene(mainMenuSceneName);
    }

    void OnDestroy()
    {
        if (playerController != null) playerController.playerDied -= WhenPlayerDies;
    }
}