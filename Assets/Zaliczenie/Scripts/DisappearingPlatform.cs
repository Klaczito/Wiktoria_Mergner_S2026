using System.Collections;
using UnityEngine;

public class DisappearingPlatform : MonoBehaviour
{
    public float delayBeforeDisappear = 0.4f;
    public float respawnTime = 3f;

    private SpriteRenderer sr;
    private Collider2D col;
    private bool isTriggered = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isTriggered && collision.gameObject.CompareTag("Player"))
            StartCoroutine(DisappearRoutine());
    }

    private IEnumerator DisappearRoutine()
    {
        isTriggered = true;
        yield return new WaitForSeconds(delayBeforeDisappear);
        sr.enabled = false;
        col.enabled = false;

        yield return new WaitForSeconds(respawnTime);
        sr.enabled = true;
        col.enabled = true;
        isTriggered = false;
    }
}