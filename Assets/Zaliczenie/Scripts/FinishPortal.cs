using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishPortal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("WYGRANA! Poziom ukończony!");
            // Na zaliczenie możesz tu przeładować scenę albo włączyć ekran wygranej:
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}