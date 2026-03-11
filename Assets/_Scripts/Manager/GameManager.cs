using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    bool levelComplete = false;
    [SerializeField] private float restartDelay = 1f;
    [SerializeField] GameObject winScreen;

    public void EndGame()
    {
        if (levelComplete == false)
        {
            levelComplete = true;
            Debug.Log("Level Complete!");

            // Here you can add code to load the next level or show a victory screen
            Invoke("Restart", restartDelay);

        }
    }

    public void CompleteLevel()
    {
        Debug.Log("Level Complete!");
        // Here you can add code to load the next level or show a victory screen
        winScreen.SetActive(true);

    }

    void Restart()
    {
        Debug.Log("Restarting Level...");
        // Here you can add code to reload the current level
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
