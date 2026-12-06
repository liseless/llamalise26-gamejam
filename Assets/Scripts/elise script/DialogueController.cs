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

    [Header("Audio")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip defaultLineSfx;
    [SerializeField] private AudioClip[] perLineSfx;

    [Header("Next Scene")]
    [SerializeField] private string nextSceneName = "GameScene";

    private int currentLineIndex = 0;
    private Coroutine typingCoroutine;
    private bool isTyping = false;

    private void Start()
    {
        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.Play();
        }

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
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            dialogueText.text = lines[currentLineIndex];
            isTyping = false;
        }
        else
        {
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
        PlayLineSound(index);

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeLine(lines[currentLineIndex]));
    }

    private void PlayLineSound(int index)
    {
        if (sfxSource == null)
        {
            return;
        }

        AudioClip clipToPlay = null;

        if (perLineSfx != null && index < perLineSfx.Length && perLineSfx[index] != null)
        {
            clipToPlay = perLineSfx[index];
        }
        else
        {
            clipToPlay = defaultLineSfx;
        }

        if (clipToPlay != null)
        {
            sfxSource.PlayOneShot(clipToPlay);
        }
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