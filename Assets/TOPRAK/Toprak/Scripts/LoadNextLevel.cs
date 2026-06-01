using UnityEngine;

public class LoadNextLevel : MonoBehaviour
{
    [Header("UI Bağlantısı")]
    public GameObject levelEndPanel; // LevelEndPanel'i buraya atayacağız

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("Oyuncu kiraza değdi!"); // Tetiklenmeyi test ediyoruz

            if (levelEndPanel != null)
            {
                levelEndPanel.SetActive(true); // LevelEndPanel'i aç
               // Time.timeScale = 0f;           // Oyunu durdur
                Debug.Log("Panel başarıyla açıldı.");
            }
            else
            {
                Debug.LogError("DİKKAT: LevelEndPanel Inspector'dan atanmamış!");
            }
        }
    }
}