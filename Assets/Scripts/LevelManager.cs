using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void LoadLevelSelect()
    {
        SceneManager.LoadScene("LevelSelect");
    }
    public void LoadStage1()
    {
        SceneManager.LoadScene("Stage1");
    }
    public void LoadStage2()
    {
        SceneManager.LoadScene("Stage2");
    }
    public void LoadResultScreen()
    {
        SceneManager.LoadScene("Results");
    }
    public void QuitGame()
    {
        Debug.Log("Quitting game");
        Application.Quit();
    }

}
