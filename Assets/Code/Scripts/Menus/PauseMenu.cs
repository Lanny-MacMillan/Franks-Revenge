using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Esc or P. Lives on the GameManager so it travels between scenes with it.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private GameManagerScript gameManager;

    public static bool IsPaused { get; private set; }

    // the basement is a surprise genre switch, so its controls only show up once you're down there
    public const string BasementScene = "Basement";
    public const string BasementHeading = "<color=#9a9a9a>IN THE BASEMENT</color>";
    private const string SectionHeading = "<color=#9a9a9a>";

    private TMP_Text controlsText;
    private string allControls;

    private void Start()
    {
        SetPaused(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (IsPaused && controlsPanel != null && controlsPanel.activeSelf)
            {
                HideControls();
            }
            else if (IsPaused)
            {
                Resume();
            }
            else if (CanPause())
            {
                Sound.Play("pause");
                SetPaused(true);
            }
        }
    }

    private bool CanPause()
    {
        if (DisableGlobals.InBattle || (gameManager != null && gameManager.gameOverUI != null && gameManager.gameOverUI.activeInHierarchy))
        {
            return false;
        }
        DialogueManager dialogue = DialogueManager.GetInstance();
        if (dialogue != null && dialogue.dialogueIsPlaying)
        {
            return false;
        }
        PlayerHealth player = FindAnyObjectByType<PlayerHealth>();
        return player == null || !player.isDead;
    }

    public void Resume()
    {
        Sound.Play("menuSelect");
        SetPaused(false);
    }

    public void ShowControls()
    {
        Sound.Play("menuSelect");
        pausePanel.SetActive(false);
        RefreshControlsText();
        controlsPanel.SetActive(true);
    }

    private void RefreshControlsText()
    {
        if (controlsText == null)
        {
            foreach (TMP_Text t in controlsPanel.GetComponentsInChildren<TMP_Text>(true))
            {
                if (t.text.Contains(BasementHeading))
                {
                    controlsText = t;
                    allControls = t.text;
                    break;
                }
            }
        }
        if (controlsText != null)
        {
            controlsText.text = ControlsFor(allControls, SceneManager.GetActiveScene().name == BasementScene);
        }
    }

    // the full controls list, minus the basement section unless you're in the basement
    public static string ControlsFor(string all, bool inBasement)
    {
        int start = all.IndexOf(BasementHeading);
        if (inBasement || start < 0)
        {
            return all;
        }
        int end = all.IndexOf(SectionHeading, start + BasementHeading.Length);
        return end < 0 ? all.Substring(0, start).TrimEnd() + "\n" : all.Substring(0, start) + all.Substring(end);
    }

    public void HideControls()
    {
        Sound.Play("menuSelect");
        controlsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void Restart()
    {
        Sound.Play("menuSelect");
        SetPaused(false);
        gameManager.restart();
    }

    public void QuitToTitle()
    {
        Sound.Play("menuSelect");
        SetPaused(false);
        gameManager.QuitToTitle();
    }

    private void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        if (pausePanel != null)
        {
            pausePanel.SetActive(paused);
        }
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (IsPaused)
        {
            IsPaused = false;
            Time.timeScale = 1f;
        }
    }
}
