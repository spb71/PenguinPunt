using UnityEngine;

public class Block : MonoBehaviour
{
    [Tooltip("How many degrees it must tip over to count as knocked down.")]
    public float knockedAngle = 45f;

    private bool counted = false;

    void Update()
    {
        if (counted) return;

        // How far the block has rotated from upright (0–180)
        float tilt = Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.z, 0f));

        if (tilt >= knockedAngle)
        {
            counted = true;
            if (LevelManager.Instance != null)
                LevelManager.Instance.BlockCleared();
            // Note: we do NOT disable the block — it stays lying there, just counted
        }
    }
}