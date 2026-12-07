using UnityEngine;

// Easy mode: a heart a basement ghost dropped. Bobs and glows in the dark, faces you like every other sprite down here,
// and gives a heart back when you walk into it (left alone while you're at full health).
public class BasementHeart : MonoBehaviour
{
    public const float Reach = 0.6f;

    private SpriteRenderer body;
    private Vector3 home;
    private float t;

    public bool Taken { get; private set; }

    // material: the basement's own sprite material (the default one is lit by 2D lights, and there are none down here)
    public void Set(Sprite heart, Material material)
    {
        var art = new GameObject("Art");
        art.transform.SetParent(transform, false);
        art.transform.localScale = Vector3.one * 1.6f;
        body = art.AddComponent<SpriteRenderer>();
        body.sprite = heart;
        if (material != null)
        {
            body.sharedMaterial = material;
        }
        home = transform.position;
    }

    private void Update()
    {
        if (Taken || body == null)
        {
            return;
        }
        t += Time.deltaTime;
        transform.position = home + Vector3.up * Mathf.Sin(t * 3f) * 0.08f;
        Camera cam = Camera.main;
        if (cam != null)
        {
            transform.rotation = Quaternion.Euler(0f, cam.transform.eulerAngles.y, 0f);
        }

        FirstPersonPlayer p = FirstPersonPlayer.Instance;
        bool full = p == null || p.Health == null || p.Health.health >= p.Health.maxHealth;
        body.color = new Color(1f, 1f, 1f, full ? 0.4f : 1f);
        if (full || p.Health.isDead)
        {
            return;
        }
        Vector3 d = p.transform.position - transform.position;
        if (d.x * d.x + d.z * d.z < Reach * Reach)
        {
            p.Health.health++;
            Sound.Play("keyPickup");
            Taken = true;
            gameObject.SetActive(false);
        }
    }
}
