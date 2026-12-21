using UnityEngine;

public class CrushingWalls : MonoBehaviour
{
    public Transform topWall;
    public Transform bottomWall;
    public float crushSpeed = 6f;
    public float moveDistance = 2.2f;

    private bool triggered = false;
    private Vector3 topStartPos;
    private Vector3 bottomStartPos;
    private float progress = 0f;

    void Start()
    {
        if (topWall != null) topStartPos = topWall.position;
        if (bottomWall != null) bottomStartPos = bottomWall.position;
    }

    void Update()
    {
        if (!triggered) return;

        if (progress < moveDistance)
        {
            float step = crushSpeed * Time.deltaTime;
            progress += step;

            if (topWall != null) topWall.position += Vector3.down * step;
            if (bottomWall != null) bottomWall.position += Vector3.up * step;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!triggered && collision.CompareTag("Player"))
        {
            triggered = true;
        }
    }

    public void ResetTrap()
    {
        triggered = false;
        progress = 0f;
        if (topWall != null) topWall.position = topStartPos;
        if (bottomWall != null) bottomWall.position = bottomStartPos;
    }
}