using UnityEngine;
using UnityEngine.SceneManagement;  
using System.Collections;

public class MoveToPlayScene : MonoBehaviour
{
    const string sceneName = "splash";
    public void moveToSplash()
    {
        SceneManager.LoadScene(sceneName);

    }

    public void QuitGame()
    {
        Application.Quit();
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
}
