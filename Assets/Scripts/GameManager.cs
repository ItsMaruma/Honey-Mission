using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (Input.GetKeyDown(KeyCode.R) && sceneName != "Menu" && sceneName != "Credits")
        {
            Restart();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && sceneName != "Menu")
        {
            MainMenu();
        }
    }

    public void GameOver()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Restart()
    {
        SoundManager.Instance?.PlayClick();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Play()
    {
        SoundManager.Instance?.PlayClick();
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
    }

    public void Credits()
    {
        SoundManager.Instance?.PlayClick();
        SceneManager.LoadScene("Credits");
    }

    public void MainMenu()
    {
        SoundManager.Instance?.PlayClick();
        SceneManager.LoadScene("Menu");
    }
}
