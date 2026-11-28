using UnityEngine;
using UnityEngine.SceneManagement;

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

    private void Start()
    {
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
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        Sound.Play("menuSelect");
        SceneManager.LoadScene(characterSelectScene);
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
