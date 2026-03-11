using UnityEngine;

public class Pushable_Object : MonoBehaviour
{
    // Size of one tile in the world
    [SerializeField] private float tileSize = 1f;

    // This method will be called when the object gets pushed
    public void Push(Vector2 direction)
    {
        Debug.Log("Object pushed in direction: " + direction);
        // Calculate where the object should move
        // Current position + direction * tile size
        Vector2 targetPosition = (Vector2)transform.position + direction * tileSize;

        // Move the object to that position
        transform.position = targetPosition;
    }
}
