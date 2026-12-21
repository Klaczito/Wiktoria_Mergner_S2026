using UnityEngine;

public class TrapTrigger : MonoBehaviour
{
    public GameObject trapObject;
    private bool triggered = false;
    private Vector3 initialTrapPos;
    private Quaternion initialTrapRot;

    void Start()
    {
        if (trapObject != null)
        {
            initialTrapPos = trapObject.transform.position;
            initialTrapRot = trapObject.transform.rotation;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!triggered && collision.CompareTag("Player"))
        {
            triggered = true;
            if (trapObject != null)
            {
                trapObject.SetActive(true);
            }
        }
    }

    public void ResetTrap()
    {
        triggered = false;
        if (trapObject != null)
        {
            trapObject.SetActive(false);
            trapObject.transform.position = initialTrapPos;
            trapObject.transform.rotation = initialTrapRot;

            Rigidbody2D rb = trapObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }
    }
}