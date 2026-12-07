using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Easy mode's menu buttons: the crayon words stay full colour (no tinting), and whichever button you're on, by mouse or
// arrow keys, grows and wiggles so you can tell. Runs on unscaled time because Pause and Game Over stop the clock.
public class KidButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public const float Grow = 1.25f;

    private Button button;
    private RectTransform label;
    private bool hovered;

    public bool Highlighted => hovered || (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject);

    public static KidButton Make(Button b)
    {
        KidButton k = b.GetComponent<KidButton>();
        if (k == null)
        {
            k = b.gameObject.AddComponent<KidButton>();
        }
        k.Setup(b);
        return k;
    }

    private void Setup(Button b)
    {
        button = b;
        var text = b.GetComponentInChildren<TMPro.TMP_Text>(true);
        label = text != null ? text.rectTransform : (RectTransform)b.transform;

        // tint the box (if any) but never the words: their colours are the whole point
        ColorBlock c = b.colors;
        c.normalColor = c.highlightedColor = c.selectedColor = Color.white;
        c.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        b.colors = c;
        if (b.targetGraphic != null && b.targetGraphic != text)
        {
            Color g = b.targetGraphic.color;
            b.targetGraphic.color = new Color(g.r, g.g, g.b, 0f); // the grey box: still clickable, just not drawn
        }
    }

    public void OnPointerEnter(PointerEventData e)
    {
        hovered = true;
    }

    public void OnPointerExit(PointerEventData e)
    {
        hovered = false;
    }

    private void OnDisable()
    {
        hovered = false;
        if (label != null)
        {
            label.localScale = Vector3.one;
            label.localRotation = Quaternion.identity;
        }
    }

    private void Update()
    {
        if (label == null)
        {
            return;
        }
        bool on = Highlighted;
        float target = on ? Grow : 1f;
        float s = Mathf.MoveTowards(label.localScale.x, target, Time.unscaledDeltaTime * 3f);
        label.localScale = Vector3.one * s;
        label.localRotation = Quaternion.Euler(0f, 0f, on ? Mathf.Sin(Time.unscaledTime * 8f) * 4f : 0f);
    }
}
