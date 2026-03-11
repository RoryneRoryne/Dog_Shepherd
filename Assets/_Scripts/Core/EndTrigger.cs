using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    public GameManager gameManager;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Sheep"))
        {
            Debug.Log("Level Complete!");

            // Here you can add code to load the next level or show a victory screen
            gameManager.CompleteLevel();
        }
    }
}
