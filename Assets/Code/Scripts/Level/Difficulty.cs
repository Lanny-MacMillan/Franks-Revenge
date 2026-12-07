using UnityEngine;

// Normal or Easy, picked on the title screen when you press Start and locked for the whole run (Restart keeps it;
// you pick again after quitting to the title). Easy: ghosts sometimes drop a heart, and beating a boss refills your hearts.
// It also turns the menus into a kids' menu, see KidMode.
public static class Difficulty
{
    public const string Key = "difficultyEasy";
    public const float HeartDropChance = 0.5f;

    public static bool Easy => PlayerPrefs.GetInt(Key) == 1;

    // only the title screen calls this, at the start of a run
    public static void PickAtStart(bool easy)
    {
        PlayerPrefs.SetInt(Key, easy ? 1 : 0);
        PlayerPrefs.Save();
    }

    // tests can swap this for a rigged coin
    public static System.Func<float> Roll = () => Random.value;

    public static bool RollHeartDrop()
    {
        return Easy && Roll() < HeartDropChance;
    }

    // a ghost on the 2D maps died at `where`: maybe leave a heart on the ground below it
    public static void GhostDied2D(Vector3 where)
    {
        if (!RollHeartDrop())
        {
            return;
        }
        Sprite heart = HeartSprite();
        if (heart == null)
        {
            return;
        }
        var go = new GameObject("DroppedHeart", typeof(SpriteRenderer));
        go.transform.position = Ground(where) + Vector3.up * 0.4f;
        go.transform.localScale = Vector3.one * 1.6f; // same size as the treetop hearts
        var sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = heart;
        sr.sortingOrder = 3;
        go.AddComponent<HeartPickup>();
    }

    // a basement ghost died at `where`: maybe leave a floating heart you walk into
    public static void GhostDiedInBasement(Vector3 where, Material spriteMaterial)
    {
        if (!RollHeartDrop())
        {
            return;
        }
        Sprite heart = HeartSprite();
        if (heart == null)
        {
            return;
        }
        var go = new GameObject("DroppedHeart");
        go.transform.position = new Vector3(where.x, 0.5f, where.z);
        go.AddComponent<BasementHeart>().Set(heart, spriteMaterial);
    }

    // Easy: bats take two bites to cost a heart. The first just knocks you back.
    private static int batBites;

    // a bat's bite landed: does this one cost a heart?
    public static bool BatBiteHurts()
    {
        if (!Easy)
        {
            return true;
        }
        batBites++;
        return batBites % 2 == 0;
    }

    public static void ResetBatBites()
    {
        batBites = 0;
    }

    // beat a boss: back to full hearts
    public static void BossBeaten()
    {
        if (!Easy)
        {
            return;
        }
        PlayerHealth p = CarriedPlayer();
        if (p != null && !p.isDead && p.health < p.maxHealth)
        {
            p.health = p.maxHealth;
            Sound.Play("keyPickup");
        }
    }

    public static PlayerHealth CarriedPlayer()
    {
        foreach (PlayerHealth p in Object.FindObjectsByType<PlayerHealth>(FindObjectsInactive.Include))
        {
            if (p.gameObject.scene.name == "DontDestroyOnLoad")
            {
                return p;
            }
        }
        return Object.FindAnyObjectByType<PlayerHealth>();
    }

    // the full heart from the HUD, so drops match the hearts you already know
    private static Sprite HeartSprite()
    {
        HealthDisplay hud = Object.FindAnyObjectByType<HealthDisplay>(FindObjectsInactive.Include);
        return hud != null ? hud.fullHeart : null;
    }

    // ghosts float, so find the solid ground under them (skipping triggers, the player and other enemies)
    private static Vector3 Ground(Vector3 from)
    {
        foreach (RaycastHit2D hit in Physics2D.RaycastAll(from, Vector2.down, 12f))
        {
            Collider2D c = hit.collider;
            if (c.isTrigger || c.GetComponentInParent<PlayerHealth>() != null || c.GetComponentInParent<EnemyGhost>() != null || c.attachedRigidbody != null && c.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic)
            {
                continue;
            }
            return hit.point;
        }
        return from;
    }
}
