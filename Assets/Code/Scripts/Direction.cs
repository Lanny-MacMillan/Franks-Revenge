using UnityEngine;

// faces the sprite the way it's actually moving (the art faces left).
// used to flip only when passing the left/right waypoints, but ghosts whose path ends exactly on a
// waypoint never passed it, so they walked right while still facing left.
public class Direction : MonoBehaviour
{
    // no longer used for facing; kept so existing scene references stay valid
    public Transform leftWayPoint;
    public Transform rightWayPoint;

    private const float minStep = 0.0001f;

    private Vector3 localScale;
    private float lastX;

    void Start()
    {
        localScale = transform.localScale;
        lastX = transform.position.x;
    }

    void LateUpdate()
    {
        float x = transform.position.x;
        if (x > lastX + minStep)
        {
            Face(-1f); // moving right
        }
        else if (x < lastX - minStep)
        {
            Face(1f); // moving left
        }
        lastX = x;
    }

    private void Face(float sign)
    {
        localScale.x = Mathf.Abs(localScale.x) * sign;
        transform.localScale = localScale;
    }
}
