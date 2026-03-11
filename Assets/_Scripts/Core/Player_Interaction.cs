using UnityEngine;

public class Player_Interaction : MonoBehaviour
{// How far the raycast checks
    [SerializeField] private float checkDistance = 1f;

    // Layer for pushable objects
    [SerializeField] private LayerMask pushLayer;

    // Direction the player is facing
    private Vector2 facingDirection = Vector2.right;

    // This function will be called when the whistle button is pressed
    public void TryPush()
    {
        Debug.DrawRay(transform.position, facingDirection * checkDistance, Color.red, 1f);
        // Shoot an invisible ray in the facing direction
        RaycastHit2D hit = Physics2D.Raycast(
            (Vector2)transform.position + facingDirection * 0.1f,     // start position
            facingDirection,        // direction
            checkDistance,          // distance
            pushLayer               // only detect objects in this layer
        );

        // If the ray hits something
        if (hit.collider != null)
        {
            // Try to get the Pushable_Object script from what we hit
            Pushable_Object pushable = hit.collider.GetComponent<Pushable_Object>();

            // If the object has the script
            if (pushable != null)
            {
                // Tell the object to push itself
                pushable.Push(facingDirection);
            }
        }
    }

    // This function lets the player update the direction they face
    public void SetFacingDirection(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            facingDirection = new Vector2(Mathf.Sign(direction.x), 0);
        }
        else
        {
            facingDirection = new Vector2(0, Mathf.Sign(direction.y));
        }
    }
}
