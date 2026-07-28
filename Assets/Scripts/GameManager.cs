using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public bool isGameOver;

    public void GameOver()
    {
        isGameOver = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // рестартим уровень
    }

    public void Restart()
    {
        SoundManager.Instance.PlayClick();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Play()
    {
        SoundManager.Instance.PlayClick();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Credits()
    {
        SoundManager.Instance.PlayClick();
        SceneManager.LoadScene("Credits");
    }

    public void MainMenu()
    {
        SoundManager.Instance.PlayClick();
        SceneManager.LoadScene("Menu");
    }
}
