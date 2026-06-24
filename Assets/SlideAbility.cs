using UnityEngine;

public class SlideAbility : MonoBehaviour
{
    public float slideBoost = 4f;
    private Rigidbody2D rb;
    private bool used = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // While the penguin is waiting to launch (Kinematic), reset for the next shot
        if (rb.bodyType == RigidbodyType2D.Kinematic)
        {
            used = false;
            return;
        }

        // Once flying (Dynamic), allow one slide per shot
        if (!used && Input.GetMouseButtonDown(0) && rb.linearVelocity.magnitude > 0.1f)
        {
            Vector2 v = rb.linearVelocity;
            rb.linearVelocity = new Vector2(v.x + Mathf.Sign(v.x) * slideBoost, v.y * 0.3f);
            used = true;
        }
    }
}