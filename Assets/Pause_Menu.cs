using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static bool GamePaused = false;
    public GameObject pauseMenuUI;

    void Start(){
        pauseMenuUI.SetActive(false);
    }

    void Update() //check for escape key presses
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GamePaused){
                Resume();
            }
            else{
                Pause();
            }
        }
    }

    public void Resume() //set game to normal
    {
        pauseMenuUI.SetActive(false);
        GamePaused = false;
    }

    void Pause() //pause the game
    {
        pauseMenuUI.SetActive(true);
        GamePaused = true;
    }

    public void QuitGame() //Quit
    {
        Debug.Log("quit");
        Application.Quit();
    }
}
