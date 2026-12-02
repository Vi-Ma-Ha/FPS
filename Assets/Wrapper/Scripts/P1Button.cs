using UnityEngine;
using UnityEngine.SceneManagement;

public class P1Button : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene(2);
    }
}
