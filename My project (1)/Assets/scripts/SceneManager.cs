using UnityEngine;

public class SceneManager : MonoBehaviour
{
    public void NewGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Scene 1");
    }

    public void LoadGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Scene 1");
    }

    public void MainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("MainMenu");
    }

    public void EndOfDemo()
    {
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Scene5");
    }

    public void Exit()
    {
        Application.Quit();
    }
}