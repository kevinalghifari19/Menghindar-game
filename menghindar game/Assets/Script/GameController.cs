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
    public string mainMenuSceneName = "MainMenu"; 
    public float gameOverAudioDelay = 0.25f; // jeda setelah mati sebelum sting bunyi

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
        yield return new WaitForSecondsRealtime(gameOverAudioDelay);            // sepersekian detik setelah mati, sting game over masuk

        if (SoundManager.Instance != null) SoundManager.Instance.PlayGameOver();

        yield return new WaitForSecondsRealtime(Mathf.Max(0f, deathDelay - gameOverAudioDelay));    // sisa waktu sampai panel muncul
        Time.timeScale = 0f;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void RetryClicked()
    {
        string target = SceneManager.GetActiveScene().name;
        if (SceneTransition.Instance != null) SceneTransition.Instance.LoadScene(target);
        else { Time.timeScale = 1f; SceneManager.LoadScene(target); }
    }

    public void MainMenuClicked()
    {
        if (SceneTransition.Instance != null) SceneTransition.Instance.LoadScene(mainMenuSceneName);
        else { Time.timeScale = 1f; SceneManager.LoadScene(mainMenuSceneName); }
    }
    

    void OnDestroy()
    {
        if (playerController != null) playerController.playerDied -= WhenPlayerDies;
    }
}