using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class DialogueController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Button continueButton;

    [Header("Dialogue Settings")]
    [TextArea(2, 5)]
    [SerializeField] private string[] lines;
    [SerializeField] private float typingSpeed = 0.03f;

    [Header("Next Scene")]
    [SerializeField] private string nextSceneName = "GameScene";

    private int currentLineIndex = 0;
    private Coroutine typingCoroutine;
    private bool isTyping = false;

    private void Start()
    {
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(OnContinuePressed);
        }

        if (lines != null && lines.Length > 0)
        {
            StartLine(0);
        }
        else
        {
            LoadNextScene();
        }
    }

    public void OnContinuePressed()
    {
        if (isTyping)
        {
            // Finish rolling out the current line immediately
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            dialogueText.text = lines[currentLineIndex];
            isTyping = false;
        }
        else
        {
            // Move to the next line, or load the next scene if finished
            currentLineIndex++;
            if (currentLineIndex < lines.Length)
            {
                StartLine(currentLineIndex);
            }
            else
            {
                LoadNextScene();
            }
        }
    }

    private void StartLine(int index)
    {
        currentLineIndex = index;
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeLine(lines[currentLineIndex]));
    }

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in line)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    private void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}