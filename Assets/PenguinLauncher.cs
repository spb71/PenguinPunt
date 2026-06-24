using UnityEngine;
using System.Collections;

public class PenguinLauncher : MonoBehaviour
{
    [Header("References")]
    public Rigidbody2D penguinRb;
    public LineRenderer trajectoryLine;

    [Header("Tuning")]
    public float launchPower = 4f;
    public float maxDragDistance = 3.5f;
    public int trajectoryPoints = 30;
    public float resetDelay = 3f;   // seconds to watch a shot before the next penguin

    private Vector2 startPoint;
    private bool isDragging = false;
    private bool canLaunch = true;

    void Start()
    {
        startPoint = penguinRb.position;
        ReadyPenguin();
        if (trajectoryLine != null) trajectoryLine.positionCount = 0;
    }

    void Update()
    {
        if (!canLaunch) return;

        if (Input.GetMouseButtonDown(0))
            isDragging = true;

        if (isDragging && Input.GetMouseButton(0))
            DrawTrajectory(startPoint, GetLaunchVelocity());

        if (isDragging && Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            Launch(GetLaunchVelocity());
        }
    }

    Vector2 GetLaunchVelocity()
    {
        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dragVector = mouseWorld - startPoint;
        if (dragVector.magnitude > maxDragDistance)
            dragVector = dragVector.normalized * maxDragDistance;
        return -dragVector * launchPower;   // drag toward the target
    }

    void ReadyPenguin()
    {
        penguinRb.position = startPoint;
        penguinRb.linearVelocity = Vector2.zero;   // Older Unity: penguinRb.velocity
        penguinRb.angularVelocity = 0f;
        penguinRb.rotation = 0f;
        penguinRb.bodyType = RigidbodyType2D.Kinematic;
        canLaunch = true;
    }

    void Launch(Vector2 velocity)
    {
        penguinRb.bodyType = RigidbodyType2D.Dynamic;
        penguinRb.linearVelocity = velocity;       // Older Unity: penguinRb.velocity
        canLaunch = false;
        if (trajectoryLine != null) trajectoryLine.positionCount = 0;

        if (LevelManager.Instance != null)
            LevelManager.Instance.UsePenguin();

        StartCoroutine(AfterLaunch());
    }

    IEnumerator AfterLaunch()
    {
        yield return new WaitForSeconds(resetDelay);

        if (LevelManager.Instance != null && LevelManager.Instance.HasPenguinsLeft())
            ReadyPenguin();                         // bring up the next penguin
        else if (LevelManager.Instance != null)
            LevelManager.Instance.CheckComplete();      // out of penguins — did we win?
    }

    void DrawTrajectory(Vector2 origin, Vector2 velocity)
    {
        if (trajectoryLine == null) return;
        trajectoryLine.positionCount = trajectoryPoints;
        float step = 0.05f, t = 0f;
        for (int i = 0; i < trajectoryPoints; i++)
        {
            float x = origin.x + velocity.x * t;
            float y = origin.y + velocity.y * t + 0.5f * Physics2D.gravity.y * t * t;
            trajectoryLine.SetPosition(i, new Vector3(x, y, 0f));
            t += step;
        }
    }
}