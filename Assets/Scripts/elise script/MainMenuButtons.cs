using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuB : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string gameplaySceneName = "EarthDialog1";

    [Header("Optional Panels")]
    [SerializeField] private GameObject optionsPanel;

    private void Start()
    {
        // Make sure time isn't paused if returning from a pause menu
        Time.timeScale = 1f;

        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void ToggleOptions()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(!optionsPanel.activeSelf);
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}