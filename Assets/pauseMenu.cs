using UnityEngine;
using UnityEngine.SceneManagement;

public class pauseMenu : MonoBehaviour
{

    [SerializeField]
    private GameObject pauseMenuUI;
    [SerializeField]
    private GameObject resumeMenuUI;
    GameManager GM;
    [SerializeField]
    private GameObject leftBtn, rightBtn, jumpBtn, shootBtn, goHome;
    bool isPaused = false;

    private void Start()
    {
        GM = FindFirstObjectByType<GameManager>();
        pauseMenuUI.SetActive(false);
        resumeMenuUI.SetActive(false);
        goHome.SetActive(false);
      
        
    }

    private void Update()
    {
        if (GM.gameStarted == true)
        {
            pauseMenuUI.SetActive(true);
        }
    }

    public void TogglePause()
    { 
    
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void returnHome() 
    {
        //load another scene
        SceneManager.LoadScene("SplashMenu");
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public void PauseGame()
    { 

        isPaused = true;
        resumeMenuUI.SetActive(true);
        pauseMenuUI.SetActive(false);
        goHome.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;

        leftBtn.SetActive(false);
        rightBtn.SetActive(false);
        jumpBtn.SetActive(false);
        shootBtn.SetActive(false);
    }

    public void ResumeGame()
    {
        isPaused = false;
        pauseMenuUI.SetActive(true);
        resumeMenuUI.SetActive(false);
        goHome.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;

        leftBtn.SetActive(true);
        rightBtn.SetActive(true);
        jumpBtn.SetActive(true);
        shootBtn.SetActive(true);
    }
}
