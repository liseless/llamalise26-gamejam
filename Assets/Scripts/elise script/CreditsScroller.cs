using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsScroller : MonoBehaviour
{
    [Header("Credits UI")]
    [SerializeField] private RectTransform creditsRect;
    [SerializeField] private float scrollSpeed = 60f;
    [SerializeField] private float endYPosition = 1200f;

    [Header("Next Scene")]
    [SerializeField] private string nextSceneName = "MainMenu";
    [SerializeField] private float endDelay = 1.5f;

    private float endTimer = 0f;
    private bool finishedScrolling = false;

    private void Update()
    {
        if (creditsRect == null)
        {
            return;
        }

        if (!finishedScrolling)
        {
            creditsRect.anchoredPosition += Vector2.up * (scrollSpeed * Time.deltaTime);

            if (creditsRect.anchoredPosition.y >= endYPosition)
            {
                finishedScrolling = true;
            }
        }
        else
        {
            endTimer += Time.deltaTime;
            if (endTimer >= endDelay)
            {
                LoadNextScene();
            }
        }
    }

    public void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}