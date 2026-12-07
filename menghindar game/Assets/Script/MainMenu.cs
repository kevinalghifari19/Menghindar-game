using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "SampleScene";

    void Start() { Time.timeScale = 1f; }

    public void PlayClicked()
    {
        if (SceneTransition.Instance != null) SceneTransition.Instance.LoadScene(gameSceneName);
        else SceneManager.LoadScene(gameSceneName);
    }

    public void ExitClicked() { Application.Quit(); }
}