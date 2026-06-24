using UnityEngine;

public class PenguinFlight : MonoBehaviour
{
    [Tooltip("ON = tumble/spin through the air. OFF = point along the flight path.")]
    public bool spin = false;
    public float spinSpeed = 360f;   // degrees per second when spinning

    private Rigidbody2D rb;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void Update()
    {
        // Only animate orientation while actually flying
        if (rb.bodyType != RigidbodyType2D.Dynamic) return;

        if (spin)
        {
            transform.Rotate(0f, 0f, -spinSpeed * Time.deltaTime);
        }
        else if (rb.linearVelocity.sqrMagnitude > 0.05f)   // Older Unity: rb.velocity
        {
            Vector2 v = rb.linearVelocity;                 // Older Unity: rb.velocity
            float angle = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}