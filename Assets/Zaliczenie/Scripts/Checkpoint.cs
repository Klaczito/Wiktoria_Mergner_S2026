using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!activated && collision.CompareTag("Player"))
        {
            activated = true;
            collision.GetComponent<PlayerController>().SetCheckpoint(transform.position);
            GetComponent<SpriteRenderer>().color = Color.green;
        }
    }
}