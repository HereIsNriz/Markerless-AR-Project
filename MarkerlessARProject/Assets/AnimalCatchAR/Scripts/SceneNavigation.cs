using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    public void OpenCatchScene()
    {
        SceneManager.LoadScene(1);
    }
    public void OpenCollectionScene()
    {
        SceneManager.LoadScene(2);
    }
    public void OpenMainMenu()
    {
        SceneManager.LoadScene(0);
    }
    public void ExitApp()
    {
        Application.Quit();
    }
}