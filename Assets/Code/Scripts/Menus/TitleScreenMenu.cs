using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleScreenMenu : MonoBehaviour
{
    [SerializeField] private string characterSelectScene = "Intro";
    [SerializeField] private float screamDelay = 0.35f; // the title shows first, then the scream
    [SerializeField] private float screamPitch = 0.85f; // below 1 = slower and deeper

    // set by the splash, so only the first title after launch screams
    public static bool ScreamOnArrival;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetScream()
    {
        ScreamOnArrival = false;
    }

    // START GAME opens a Normal / Easy choice in place of Start and Quit. Esc goes back.
    public const string NormalButtonName = "NormalButton";
    public const string EasyButtonName = "EasyButton";
    public const string PickPrompt = "PICK ONE. NO TAKE-BACKS.";
    private Button startButton;
    private Button quitButton;
    private Button normalButton;
    private Button easyButton;
    private TMP_Text prompt;
    private bool easySelected;

    public bool Picking { get; private set; }

    private void Start()
    {
        KidMode.Off();
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        if (ScreamOnArrival)
        {
            ScreamOnArrival = false;
            Invoke(nameof(Scream), screamDelay);
        }
    }

    private void Scream()
    {
        Sound.Play("jumpScare", 1f, screamPitch);
    }

    private void Update()
    {
        bool enter = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
        if (!Picking)
        {
            if (enter)
            {
                StartGame();
            }
            return;
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePicker();
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            Select(!easySelected);
        }
        else if (enter)
        {
            Choose(easySelected);
        }
    }

    // the START GAME button: first time it asks how hard you want it
    public void StartGame()
    {
        Sound.Play("menuSelect");
        if (!Picking)
        {
            OpenPicker();
        }
    }

    public void OpenPicker()
    {
        if (normalButton == null && !BuildPicker())
        {
            Choose(false); // no buttons to copy (shouldn't happen): just start a Normal run
            return;
        }
        Picking = true;
        startButton.gameObject.SetActive(false);
        quitButton.gameObject.SetActive(false);
        normalButton.gameObject.SetActive(true);
        easyButton.gameObject.SetActive(true);
        prompt.gameObject.SetActive(true);
        Select(false);
    }

    public void ClosePicker()
    {
        Sound.Play("menuSelect");
        Picking = false;
        normalButton.gameObject.SetActive(false);
        easyButton.gameObject.SetActive(false);
        prompt.gameObject.SetActive(false);
        startButton.gameObject.SetActive(true);
        quitButton.gameObject.SetActive(true);
    }

    // locks the difficulty in for this run and starts it
    public void Choose(bool easy)
    {
        Sound.Play("menuSelect");
        Picking = false;
        Difficulty.PickAtStart(easy);
        KidMode.Refresh();
        SceneManager.LoadScene(characterSelectScene);
    }

    private void Select(bool easy)
    {
        if (easySelected != easy)
        {
            Sound.Play("menuMove");
        }
        easySelected = easy;
        Label(normalButton).text = easy ? "NORMAL" : "> NORMAL <";
        Label(easyButton).text = KidMode.Crayon(easy ? "> easy <" : "easy");
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject((easy ? easyButton : normalButton).gameObject);
        }
    }

    // Normal and Easy are copies of Start and Quit, in the same spots; the prompt is a copy of Start's label above them
    private bool BuildPicker()
    {
        foreach (Button b in FindObjectsByType<Button>(FindObjectsInactive.Include))
        {
            if (b.name == "StartGameButton") startButton = b;
            if (b.name == "QuitGameButton") quitButton = b;
        }
        if (startButton == null || quitButton == null)
        {
            return false;
        }
        normalButton = Copy(startButton, NormalButtonName, () => Choose(false));
        easyButton = Copy(quitButton, EasyButtonName, () => Choose(true));
        TMP_Text easyLabel = Label(easyButton);
        if (KidMode.Font != null)
        {
            easyLabel.font = KidMode.Font;
            easyLabel.fontSize *= KidMode.SizeBoost;
        }
        KidButton.Make(easyButton); // full crayon colours, and it grows when you're on it

        prompt = Instantiate(Label(startButton), startButton.transform.parent);
        prompt.name = "PickPrompt";
        prompt.raycastTarget = false;
        prompt.text = PickPrompt;
        prompt.fontSize *= 0.6f;
        prompt.enableAutoSizing = false;
        var pr = prompt.rectTransform;
        var sr = (RectTransform)startButton.transform;
        pr.anchorMin = pr.anchorMax = sr.anchorMin;
        pr.pivot = new Vector2(0.5f, 0.5f);
        pr.sizeDelta = new Vector2(sr.sizeDelta.x * 2f, sr.sizeDelta.y * 0.6f);
        pr.anchoredPosition = sr.anchoredPosition + new Vector2(0f, sr.sizeDelta.y * 0.85f);
        prompt.gameObject.SetActive(false);
        return true;
    }

    private static Button Copy(Button from, string name, UnityEngine.Events.UnityAction onClick)
    {
        Button b = Instantiate(from, from.transform.parent);
        b.name = name;
        b.onClick = new Button.ButtonClickedEvent();
        b.onClick.AddListener(onClick);
        b.gameObject.SetActive(false);
        return b;
    }

    private static TMP_Text Label(Button b)
    {
        return b.GetComponentInChildren<TMP_Text>(true);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
