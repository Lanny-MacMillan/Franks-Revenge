using System.Collections;
using UnityEngine;

// each lever flips only itself. every lever set to match the wall scratches drops the key past more shelves,
// so you can see you're on the right track. a wrong pull jams the levers: they reset, the shelves slide back
// and the key returns to the top.
public class WoodshedPuzzle : MonoBehaviour
{
    [SerializeField] private WoodshedLever[] levers;
    [SerializeField] private bool[] target = { true, false, true, true };
    [SerializeField] private string solvedFlag = "woodshedSolved";

    [Header("Key drop")]
    [SerializeField] private Transform[] dropShelves; // top to bottom
    [SerializeField] private float floorY = -8.0f;
    [SerializeField] private float shelfDelay = 0.25f;
    [SerializeField] private Item.ItemType reward = Item.ItemType.BathroomKey;

    [Header("Jam / reset")]
    [SerializeField] private float resetDelay = 0.6f;
    [SerializeField] private float shakeAmount = 0.06f;

    private bool[] state;
    private bool busy;
    private Vector3 keyStart;
    private bool hasKeyStart;

    public bool Solved { get; private set; }

    private void Start()
    {
        state = new bool[levers.Length];
        Solved = PlayerPrefs.GetInt(solvedFlag) == 1;

        ItemWorld key = FindKey();
        if (key != null)
        {
            keyStart = key.transform.position;
            hasKeyStart = true;
            SetGrabbable(key, Solved);
        }

        if (Solved)
        {
            for (int i = 0; i < state.Length; i++)
            {
                state[i] = target[i];
            }
            foreach (Transform shelf in dropShelves)
            {
                shelf.gameObject.SetActive(false);
            }
            if (key != null)
            {
                key.transform.position = new Vector3(key.transform.position.x, floorY, key.transform.position.z);
            }
        }
        Refresh();
    }

    public void Pull(int index)
    {
        if (Solved || busy)
        {
            return;
        }

        state[index] = !state[index];
        Refresh();

        if (state[index] != target[index])
        {
            StartCoroutine(Jam());
            return;
        }

        if (Matches(target))
        {
            Solved = true;
            PlayerPrefs.SetInt(solvedFlag, 1);
            PlayerPrefs.Save();
        }
        StartCoroutine(DropKey(ShelvesOpen()));
    }

    public bool LeverUp(int index)
    {
        return state[index];
    }

    // spread the shelves evenly over the pulls the pattern needs (6 shelves, 3 levers to raise = 2 shelves a pull)
    private int ShelvesOpen()
    {
        if (Matches(target))
        {
            return dropShelves.Length;
        }
        int needed = 0;
        int done = 0;
        for (int i = 0; i < state.Length; i++)
        {
            if (target[i])
            {
                needed++;
                if (state[i])
                {
                    done++;
                }
            }
        }
        return needed == 0 ? dropShelves.Length : done * dropShelves.Length / needed;
    }

    private IEnumerator Jam()
    {
        busy = true;
        Vector3[] start = new Vector3[levers.Length];
        for (int i = 0; i < levers.Length; i++)
        {
            start[i] = levers[i].transform.localPosition;
        }
        float t = 0f;
        while (t < resetDelay)
        {
            for (int i = 0; i < levers.Length; i++)
            {
                levers[i].transform.localPosition = start[i] + (Vector3)(Random.insideUnitCircle * shakeAmount);
            }
            t += Time.deltaTime;
            yield return null;
        }
        for (int i = 0; i < levers.Length; i++)
        {
            levers[i].transform.localPosition = start[i];
            state[i] = false;
        }
        Refresh();

        // shelves slide back in and the key goes back to the top
        foreach (Transform shelf in dropShelves)
        {
            shelf.gameObject.SetActive(true);
        }
        ItemWorld key = FindKey();
        if (key != null && hasKeyStart)
        {
            key.transform.position = keyStart;
        }
        busy = false;
    }

    // open shelves from the top down until `open` are gone, dropping the key onto the next shelf each time
    private IEnumerator DropKey(int open)
    {
        busy = true;
        ItemWorld key = FindKey();
        for (int s = 0; s < dropShelves.Length && s < open; s++)
        {
            Transform shelf = dropShelves[s];
            if (!shelf.gameObject.activeSelf)
            {
                continue;
            }
            yield return new WaitForSeconds(shelfDelay);
            shelf.gameObject.SetActive(false);
            if (key != null)
            {
                float nextY = floorY;
                foreach (Transform below in dropShelves)
                {
                    if (below.gameObject.activeSelf)
                    {
                        nextY = below.position.y + 0.25f;
                        break;
                    }
                }
                key.transform.position = new Vector3(key.transform.position.x, nextY, key.transform.position.z);
            }
        }
        if (key != null && Solved)
        {
            SetGrabbable(key, true);
        }
        busy = false;
    }

    // the lower shelves are in reach, so the key can't be picked up until it's on the floor
    private static void SetGrabbable(ItemWorld key, bool grabbable)
    {
        foreach (Collider2D c in key.GetComponents<Collider2D>())
        {
            c.enabled = grabbable;
        }
    }

    private ItemWorld FindKey()
    {
        foreach (ItemWorld item in FindObjectsByType<ItemWorld>(FindObjectsInactive.Exclude))
        {
            if (item.GetItem() != null && item.GetItem().itemType == reward)
            {
                return item;
            }
        }
        return null;
    }

    private void Refresh()
    {
        for (int i = 0; i < levers.Length; i++)
        {
            levers[i].Show(state[i]);
        }
    }

    private bool Matches(bool[] pattern)
    {
        for (int i = 0; i < state.Length; i++)
        {
            if (state[i] != pattern[i])
            {
                return false;
            }
        }
        return true;
    }
}
