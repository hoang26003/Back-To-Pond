using UnityEngine;
using UnityEngine.Tilemaps;

public class FrogBehavior : MonoBehaviour
{
    public Sprite crySprite;
    public Sprite normalSprite;
    public Tilemap tilemap;
    public GameObject frogObject;

    private Vector3Int currentCellPos;
    private SpriteRenderer spriteRenderer;
    private GameManager gameManager;

    void Start()
    {
        currentCellPos = tilemap.WorldToCell(frogObject.transform.position);
        SnapToGrid(currentCellPos);

        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = crySprite;

        gameManager = FindFirstObjectByType<GameManager>();
        gameManager.RegisterFrog(this);
    }

    public void SetInPond(bool isInPond)
    {
        spriteRenderer.sprite = isInPond ? normalSprite : crySprite;
        gameManager.CheckLevelComplete();
    }

    public bool IsCrying()
    {
        return spriteRenderer.sprite == crySprite;
    }

    void SnapToGrid(Vector3Int cell)
    {
        Vector3 snappedPos = tilemap.GetCellCenterWorld(cell);
        frogObject.transform.position = snappedPos;
    }
}