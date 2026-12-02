using UnityEngine;
using UnityEngine.SceneManagement;

public class P2Button : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene(3);
    }
}
