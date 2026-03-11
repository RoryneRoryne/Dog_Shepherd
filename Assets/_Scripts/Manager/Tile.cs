using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] private Color baseColor, offsetColor;
    [SerializeField] private GameObject highlight;
    private SpriteRenderer spriteRend;



    public void Init(bool isOffset)
    {
        spriteRend = GetComponent<SpriteRenderer>();
        spriteRend.color = isOffset ? offsetColor : baseColor;
    }

    void OnMouseEnter()
    {
        Debug.Log("Mouse Entered");
        highlight.SetActive(true);
    }

    void OnMouseExit()
    {
        Debug.Log("Mouse Exited");
        highlight.SetActive(false);
    }
}
