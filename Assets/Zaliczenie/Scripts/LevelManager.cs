using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    public int totalCollectibles = 6;
    private int collectedCount = 0;

    public GameObject portalObject;
    public AudioClip portalOpenSound;
    private AudioSource audioSource;
    private bool portalOpened = false;

    void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();

        // Portal JEST widoczny od początku jako wyłączony/szary, żeby było wiadomo, gdzie jest meta
        if (portalObject != null)
        {
            portalObject.SetActive(true);
            Collider2D col = portalObject.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
            SpriteRenderer sr = portalObject.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = new Color(0.35f, 0.35f, 0.4f, 0.5f); // Ciemny, nieaktywny
        }
    }

    public void AddCollectible()
    {
        collectedCount++;
        if (collectedCount >= totalCollectibles && !portalOpened)
        {
            OpenPortal();
        }
    }

    private void OpenPortal()
    {
        portalOpened = true;
        if (portalObject != null)
        {
            Collider2D col = portalObject.GetComponent<Collider2D>();
            if (col != null) col.enabled = true;
            SpriteRenderer sr = portalObject.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = new Color(0.75f, 0.15f, 1f, 1f); // Jasnofioletowy — aktywny!
        }

        if (portalOpenSound != null && audioSource != null)
            audioSource.PlayOneShot(portalOpenSound);
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 22;
        style.normal.textColor = Color.white;

        if (!portalOpened)
            GUI.Label(new Rect(20, 20, 450, 40), $"Znajdźki: {collectedCount} / {totalCollectibles}", style);
        else
            GUI.Label(new Rect(20, 20, 550, 40), "PORTAL OTWARTY! Biegnij na koniec mapy!", style);
    }
}