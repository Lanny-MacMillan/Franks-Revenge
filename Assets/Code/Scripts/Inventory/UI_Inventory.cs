using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UI_Inventory : MonoBehaviour
{
    private Inventory inventory;
    private Transform itemSlotContainer;
    private Transform itemSlotTemplate;

    [Header("Keys")]
    [SerializeField]
    private Sprite bedroomKey; // 1st
    [SerializeField]
    private Sprite woodshedKey; // 2nd
    [SerializeField]
    private Sprite bathroomKey; // 3rd
    [SerializeField]
    private Sprite treehouseKey; // 4th
    [SerializeField]
    private Sprite basementKey; // 5th
    [SerializeField]
    private Sprite cross; // 6th
    [SerializeField]
    private Sprite kitchenKey;



    // the bar along the top of the screen, in the HUD canvas's units
    public const float SlotSize = 85f;
    public const float SlotGap = 15f;
    public const float BarScale = 0.55f;
    public const float BarMaxWidth = 470f;
    public const float BarTopMargin = 6f;

    private void Awake()
    {
        itemSlotContainer = transform.Find("itemSlotContainer");
        itemSlotTemplate = itemSlotContainer.Find("itemSlotTemplate");
        PinToTop();
        LayoutBar(0);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        ShowFor(SceneManager.GetActiveScene().name);
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ShowFor(scene.name);
    }

    // the basement is first person and has no use for keys, so the bar gets out of the way down there
    public static bool ShowsIn(string scene)
    {
        return scene != PauseMenu.BasementScene;
    }

    private void ShowFor(string scene)
    {
        if (itemSlotContainer != null)
        {
            itemSlotContainer.gameObject.SetActive(ShowsIn(scene));
        }
    }

    // top centre of the screen at any screen shape, instead of floating off the middle
    private void PinToTop()
    {
        var self = (RectTransform)transform;
        self.anchorMin = self.anchorMax = new Vector2(0.5f, 1f);
        self.pivot = new Vector2(0.5f, 1f);
        self.anchoredPosition = new Vector2(0f, -BarTopMargin);

        var bar = (RectTransform)itemSlotContainer;
        bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 1f);
        bar.pivot = new Vector2(0.5f, 1f);
        bar.anchoredPosition = Vector2.zero;
    }

    // one row of slots, centred; past BarMaxWidth everything shrinks so it all stays on one row
    public void LayoutBar(int count)
    {
        var bar = (RectTransform)itemSlotContainer;
        float width = Mathf.Max(1, count) * (SlotSize + SlotGap) - SlotGap;
        bar.sizeDelta = new Vector2(width, SlotSize);
        bar.localScale = Vector3.one * Mathf.Min(BarScale, BarMaxWidth / width);

        GridLayoutGroup grid = itemSlotContainer.GetComponent<GridLayoutGroup>();
        if (grid != null)
        {
            grid.constraint = GridLayoutGroup.Constraint.FixedRowCount;
            grid.constraintCount = 1;
            grid.cellSize = new Vector2(SlotSize, SlotSize);
            grid.spacing = new Vector2(SlotGap, 0f);
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.childAlignment = TextAnchor.UpperCenter;
        }
    }

    public void SetInventory(Inventory inventory)
    {
        this.inventory = inventory;

        inventory.OnItemListChanged += Inventory_OnItemListChanged;

        RefreshInventoryItems();
    }

    private void Inventory_OnItemListChanged(object sender, System.EventArgs e)
    {
        RefreshInventoryItems();
    }

    private void RefreshInventoryItems ()
    {
        // a scene's placeholder copy can call this before its Awake ran
        if (itemSlotContainer == null)
        {
            return;
        }

        foreach (Transform child in itemSlotContainer)
        {
            if (child == itemSlotTemplate) continue;
            Destroy(child.gameObject);
        }


        // one row centred along the top of the screen; it shrinks to fit when you're carrying a lot
        int count = inventory.GetItemList().Count;
        LayoutBar(count);

        foreach (Item item in inventory.GetItemList())
        {
            RectTransform itemSlotRectTransform = Instantiate(itemSlotTemplate, itemSlotContainer).GetComponent<RectTransform>();
            itemSlotRectTransform.gameObject.SetActive(true);
            itemSlotRectTransform.localScale = Vector3.one;
            Image image = itemSlotRectTransform.Find("image").GetComponent<Image>();
            image.sprite = item.GetSprite();

            if (image.sprite == bedroomKey)
            {
                PlayerPrefs.SetInt("bedroomDoor", 1);
                Debug.Log("SET PLAYER PREFS TO 1 FOR : " + image.sprite);
            }
            else if (image.sprite == woodshedKey)
            {
                PlayerPrefs.SetInt("woodshedDoor", 1);
                Debug.Log("SET PLAYER PREFS TO 1 FOR : " + image.sprite);
            }
            else if (image.sprite == bathroomKey)
            {
                PlayerPrefs.SetInt("bathroomDoor", 1);
                Debug.Log("SET PLAYER PREFS TO 1 FOR : " + image.sprite);
            }
            else if (image.sprite == treehouseKey)
            {
                PlayerPrefs.SetInt("treehouseDoor", 1);
                Debug.Log("SET PLAYER PREFS TO 1 FOR : " + image.sprite);
            }
            else if (image.sprite == basementKey)
            {
                PlayerPrefs.SetInt("basementDoor", 1);
                Debug.Log("SET PLAYER PREFS TO 1 FOR : " + image.sprite);
            }
            else if (image.sprite == kitchenKey)
            {
                PlayerPrefs.SetInt("kitchenDoor", 1);
            }
            else if (image.sprite == cross)
            {
                PlayerPrefs.SetInt("cross", 1);
                Debug.Log("SET PLAYER PREFS TO 1 FOR POWERUP: " + image.sprite);
            }
            else
            {
                PlayerPrefs.SetInt(item.PrefKey(), 1);
            }
        }
    }
}