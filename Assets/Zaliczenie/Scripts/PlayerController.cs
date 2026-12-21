using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Ruch i Skok")]
    public float moveSpeed = 7f;
    public float jumpForce = 9.5f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Teleportacja (E)")]
    public float teleportDistance = 5f;
    public float teleportCooldown = 2.5f;
    public GameObject flashEffectPrefab;
    public AudioClip teleportSound;
    public AudioClip teleportReadySound;
    public Color fadedColor = new Color(1f, 1f, 1f, 0.45f);

    [Header("CheckPoint i Śmierć")]
    public Vector2 currentRespawnPosition;
    private bool isDead = false;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private AudioSource audioSource;
    private Color originalColor;

    private float moveInput;
    private float verticalInput;
    private bool isGrounded;
    private float facingDirection = 1f;
    private bool canTeleport = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        originalColor = sr.color;
        currentRespawnPosition = transform.position;
    }

    void Update()
    {
        if (isDead) return;

        // Odczyt kierunku w poziomie (A/D oraz strzałki Lewo/Prawo)
        moveInput = 0f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) moveInput = 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) moveInput = -1f;

        // Odczyt kierunku w pionie (W/S oraz strzałki Góra/Dół)
        verticalInput = 0f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) verticalInput = 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) verticalInput = -1f;

        if (moveInput != 0)
        {
            facingDirection = moveInput;
            sr.flipX = (facingDirection < 0);
        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Skok (W lub strzałka w górę)
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        // Teleportacja (E)
        if (Input.GetKeyDown(KeyCode.E) && canTeleport)
        {
            StartCoroutine(DoTeleport());
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }

    private IEnumerator DoTeleport()
    {
        canTeleport = false;

        if (flashEffectPrefab != null)
            Destroy(Instantiate(flashEffectPrefab, transform.position, Quaternion.identity), 0.4f);

        Vector2 direction = new Vector2(moveInput, verticalInput);
        if (direction == Vector2.zero)
        {
            direction = new Vector2(facingDirection, 0f);
        }
        else
        {
            direction.Normalize();
        }

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, teleportDistance, groundLayer);

        Vector3 targetPos = (hit.collider != null)
            ? (Vector3)(hit.point - direction * 0.55f)
            : transform.position + (Vector3)(direction * teleportDistance);

        transform.position = targetPos;
        rb.velocity = new Vector2(rb.velocity.x, 0f);

        if (teleportSound != null && audioSource != null)
            audioSource.PlayOneShot(teleportSound);

        if (flashEffectPrefab != null)
            Destroy(Instantiate(flashEffectPrefab, transform.position, Quaternion.identity), 0.4f);

        float elapsed = 0f;
        while (elapsed < teleportCooldown)
        {
            elapsed += Time.deltaTime;
            sr.color = Color.Lerp(fadedColor, originalColor, elapsed / teleportCooldown);
            yield return null;
        }

        sr.color = originalColor;
        canTeleport = true;

        if (teleportReadySound != null && audioSource != null)
            audioSource.PlayOneShot(teleportReadySound);
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        Invoke(nameof(Respawn), 0.3f);
    }

    private void Respawn()
    {
        transform.position = currentRespawnPosition;
        rb.velocity = Vector2.zero;
        isDead = false;

        TrapTrigger[] traps = FindObjectsOfType<TrapTrigger>();
        foreach (TrapTrigger trap in traps)
        {
            trap.ResetTrap();
        }

        CrushingWalls[] crushers = FindObjectsOfType<CrushingWalls>();
        foreach (CrushingWalls c in crushers)
        {
            c.ResetTrap();
        }
    }

    public void SetCheckpoint(Vector2 newPos)
    {
        currentRespawnPosition = newPos;
    }
}