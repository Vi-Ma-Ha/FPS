using UnityEngine;
using UnityEngine.SceneManagement;

public class P5Button : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene(0);
    }
}
