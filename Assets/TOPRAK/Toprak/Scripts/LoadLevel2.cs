using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadNextLevel2 : MonoBehaviour
{
    public int nextSceneIndex;

    public void LoadLevel()
    {
        SceneManager.LoadScene(nextSceneIndex);
    }
}