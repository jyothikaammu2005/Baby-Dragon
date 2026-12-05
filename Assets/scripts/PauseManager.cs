using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel; // Reference to the pause menu UI
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   public void PauseGame()
    {

        pausePanel.SetActive(true); // Show the pause menu UI
        Time.timeScale = 0f; // Pause the game by setting time scale to 0

    }
    public void ResumeGame()
    {
        pausePanel.SetActive(false); // Hide the pause menu UI
        Time.timeScale = 1f; // Resume the game by setting time scale back to 1
    }
    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Ensure time scale is reset to 1 before loading the main menu
        SceneManager.LoadScene("MainMenu"); // Load the main menu scene
    }
    public void RestartLevel()
    {
        Time.timeScale = 1f; // Ensure time scale is reset to 1 before reloading the level
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reload the current level
    }
}
