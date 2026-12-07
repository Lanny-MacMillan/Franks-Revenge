using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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

    // Pause > Codes: built from copies of the Controls button and screen, so it looks like the rest of the menu
    public const string CodesButtonName = "CODESButton";
    public const string CodesPanelName = "CodesPanel";
    public const string CodesTitle = "CODES";
    private GameObject codesPanel;
    private TMP_Text codesText;
    private string typed = "";
    private string codeMessage = "";

    public bool CodesOpen => codesPanel != null && codesPanel.activeSelf;

    private void Start()
    {
        BuildCodes();
        SetPaused(false);
    }

    private void Update()
    {
        if (CodesOpen)
        {
            TypeCode();
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                HideCodes();
            }
            return;
        }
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

    private void BuildCodes()
    {
        if (pausePanel == null || controlsPanel == null)
        {
            return;
        }
        Button controls = null;
        foreach (Button b in pausePanel.GetComponentsInChildren<Button>(true))
        {
            if (b.name == "CONTROLSButton")
            {
                controls = b;
            }
        }
        if (controls == null)
        {
            return;
        }
        Cheats.Font = controls.GetComponentInChildren<TMP_Text>(true).font;
        GodModeFx.Refresh();

        // a CODES button under CONTROLS, nudging the ones below it down a slot
        var controlsRect = (RectTransform)controls.transform;
        float slot = 80f;
        foreach (Button b in pausePanel.GetComponentsInChildren<Button>(true))
        {
            var r = (RectTransform)b.transform;
            if (r.parent == controlsRect.parent && r.anchoredPosition.y < controlsRect.anchoredPosition.y - 1f)
            {
                r.anchoredPosition -= new Vector2(0f, slot);
            }
        }
        Button codes = Instantiate(controls, controlsRect.parent);
        codes.name = CodesButtonName;
        codes.transform.SetSiblingIndex(controls.transform.GetSiblingIndex() + 1);
        ((RectTransform)codes.transform).anchoredPosition = controlsRect.anchoredPosition - new Vector2(0f, slot);
        codes.GetComponentInChildren<TMP_Text>(true).text = CodesTitle;
        codes.onClick = new Button.ButtonClickedEvent();
        codes.onClick.AddListener(ShowCodes);

        // the Codes screen: the Controls screen with its list swapped for what you've typed
        codesPanel = Instantiate(controlsPanel, controlsPanel.transform.parent);
        codesPanel.name = CodesPanelName;
        foreach (TMP_Text t in codesPanel.GetComponentsInChildren<TMP_Text>(true))
        {
            // (the panel is inactive here, so look through inactive parents too, or Back gets renamed CODES)
            if (t.GetComponentInParent<Button>(true) != null)
            {
                continue;
            }
            if (t.text.Contains(BasementHeading))
            {
                codesText = t;
                t.alignment = TextAlignmentOptions.Center;
            }
            else
            {
                t.text = CodesTitle;
            }
        }
        foreach (Button b in codesPanel.GetComponentsInChildren<Button>(true))
        {
            b.onClick = new Button.ButtonClickedEvent();
            b.onClick.AddListener(HideCodes);
        }
        codesPanel.SetActive(false);
    }

    public void ShowCodes()
    {
        Sound.Play("menuSelect");
        pausePanel.SetActive(false);
        typed = "";
        codeMessage = "";
        RefreshCodesText();
        codesPanel.SetActive(true);
    }

    public void HideCodes()
    {
        Sound.Play("menuSelect");
        codesPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    // letters and numbers type, Backspace rubs out, Enter tries the code
    private void TypeCode()
    {
        foreach (char c in Input.inputString)
        {
            if (c == '\b')
            {
                if (typed.Length > 0)
                {
                    typed = typed.Substring(0, typed.Length - 1);
                }
            }
            else if (c == '\n' || c == '\r')
            {
                SubmitCode(typed);
            }
            else if (char.IsLetterOrDigit(c) && typed.Length < Cheats.MaxCodeLength)
            {
                typed += char.ToUpperInvariant(c);
                codeMessage = "";
                Sound.Play("dialogueBlip");
            }
        }
        RefreshCodesText();
    }

    public Cheats.Result SubmitCode(string code)
    {
        Cheats.Result result = Cheats.Enter(code);
        typed = "";
        if (result == Cheats.Result.On)
        {
            codeMessage = "<color=#FFD700>GOD MODE UNLOCKED</color>";
            GodModeFx.Celebrate();
        }
        else if (result == Cheats.Result.Off)
        {
            codeMessage = "<color=#9a9a9a>GOD MODE OFF</color>";
            Sound.Play("menuSelect");
        }
        else
        {
            codeMessage = "<color=#F80000>NOPE</color>";
            Sound.Play("doorLocked");
        }
        RefreshCodesText();
        return result;
    }

    private void RefreshCodesText()
    {
        if (codesText == null)
        {
            return;
        }
        string cursor = Mathf.FloorToInt(Time.unscaledTime * 2f) % 2 == 0 ? "_" : " ";
        codesText.text = "TYPE A CODE, THEN ENTER\n\n<size=150%>" + typed + cursor + "</size>\n\n" + codeMessage;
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
        if (codesPanel != null)
        {
            codesPanel.SetActive(false);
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
