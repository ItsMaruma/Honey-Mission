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
        if (SceneTransition.IsTransitioning || IntroSplash.IsPlaying) return;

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
        if (SceneTransition.IsTransitioning || IntroSplash.IsPlaying) return;
        SceneTransition.LoadScene(SceneManager.GetActiveScene().buildIndex, 0.16f, 0.22f);
    }

    public void Restart()
    {
        if (SceneTransition.IsTransitioning || IntroSplash.IsPlaying) return;
        SoundManager.Instance?.PlayClick();
        SceneTransition.LoadScene(SceneManager.GetActiveScene().buildIndex, 0.16f, 0.22f);
    }

    public void Play()
    {
        if (SceneTransition.IsTransitioning || IntroSplash.IsPlaying) return;
        SoundManager.Instance?.PlayClick();
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneTransition.LoadScene(nextIndex, 0.28f, 0.32f);
        }
    }

    public void Credits()
    {
        if (SceneTransition.IsTransitioning || IntroSplash.IsPlaying) return;
        SoundManager.Instance?.PlayClick();
        SceneTransition.LoadScene("Credits", 0.28f, 0.32f);
    }

    public void MainMenu()
    {
        if (SceneTransition.IsTransitioning || IntroSplash.IsPlaying) return;
        SoundManager.Instance?.PlayClick();
        SceneTransition.LoadScene("Menu", 0.28f, 0.32f);
    }
}
