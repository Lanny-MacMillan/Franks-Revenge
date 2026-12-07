using UnityEngine;

// A glob of green goo the boss spits down the room. Strafe out of the way.
public class BossSpit : MonoBehaviour
{
    // how close the glob's centre has to come to yours to hit. The glob you see is about 0.25 wide, and in first person
    // you judge dodges from the camera, so this is the glob plus a slim body, not the 0.35 you use for walls.
    public const float HitRadius = 0.22f;
    public const float Size = 2f;

    private Vector3 velocity;
    private float life = 4f;
    private SpriteRenderer sr;

    public void Launch(Vector3 dir, float speed, Sprite sprite, Material mat)
    {
        velocity = dir.normalized * speed;
        sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sharedMaterial = mat;
        transform.localScale = Vector3.one * Size;
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }
        life -= Time.deltaTime;
        Vector3 next = transform.position + velocity * Time.deltaTime;
        BasementMaze maze = BasementMaze.Instance;
        if (life <= 0f || (maze != null && maze.Blocked(next, 0.1f)))
        {
            Destroy(gameObject);
            return;
        }
        transform.position = next;

        FirstPersonPlayer p = FirstPersonPlayer.Instance;
        // right after a hit you can't be hurt, so globs fly straight through you instead of vanishing for nothing
        if (p != null && p.CanBeHurt)
        {
            Vector3 d = p.transform.position - next;
            if (d.x * d.x + d.z * d.z < HitRadius * HitRadius)
            {
                p.Hurt(next);
                Destroy(gameObject);
                return;
            }
        }
        Camera cam = Camera.main;
        if (cam != null)
        {
            transform.rotation = Quaternion.Euler(0f, cam.transform.eulerAngles.y, 0f);
        }
    }
}
