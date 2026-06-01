using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void OyunaBasla()
    {
        SceneManager.LoadScene(0);
    }

    public void OyunaCık()
    {
        Application.Quit();
        Debug.Log("Oyundan Çıkıldı");
    }


}
