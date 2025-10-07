using UnityEngine;
using UnityEngine.SceneManagement;

public class ReplayButton : MonoBehaviour
{
    public void Replay()
    {
        // Recharge la scène active
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
