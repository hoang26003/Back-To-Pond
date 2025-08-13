using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using System.Collections;

public class CursorManager : MonoBehaviour
{
    public Tilemap tilemap;
    public Tilemap rockTilemap;
    public Tilemap pondTilemap;
    public GameObject cursorObject;

    private Vector3Int currentCellPos;
    private GameObject selectedFrog;


    float doubleTapTime = 0.3f;
    float lastTapTime = 0f;

    private void Start()
    {
        currentCellPos = tilemap.WorldToCell(cursorObject.transform.position);
        SnapToGrid(currentCellPos);
    }
    void Update()
    {
        Vector3 cursorPos = cursorObject.transform.position;

        // Xử lý double tap để thả Frog
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;
            if (touch.press.wasPressedThisFrame)
            {
                float currentTime = Time.time;

                if (selectedFrog != null && currentTime - lastTapTime <= doubleTapTime)
                {
                    selectedFrog = null;
                }

                lastTapTime = currentTime;
            }
        }

        // Nếu đang giữ Frog → di chuyển theo con trỏ
        if (selectedFrog != null)
        {
            selectedFrog.transform.position = cursorPos;
            return;
        }
    }

    public void MoveCursor(Vector3Int direction)
    {
        Vector3Int targetCell = currentCellPos + direction;

        // Ngăn di chuyển vào tile chướng ngại
        if ((rockTilemap != null && rockTilemap.GetTile(targetCell)) ||
            (pondTilemap != null && pondTilemap.GetTile(targetCell)))
        {
            return;
        }

        // Nếu đang giữ Frog → không cho vào ô có Frog khác
        if (selectedFrog != null && IsOtherFrogInCell(targetCell))
        {
            return;
        }

        // ✅ Di chuyển con trỏ
        currentCellPos = targetCell;
        SnapToGrid(currentCellPos);
        Vector3 targetWorldPos = tilemap.GetCellCenterWorld(currentCellPos);
        transform.position = targetWorldPos;

        // ✅ Kiểm tra va chạm với ếch ở vị trí mới
        Collider2D hit = Physics2D.OverlapPoint(cursorObject.transform.position);
        if (hit != null && hit.CompareTag("Frog"))
        {
            selectedFrog = hit.gameObject;
            Debug.Log("🐸 Cursor chạm ếch: " + selectedFrog.name);
        }
    }


    bool IsOtherFrogInCell(Vector3Int cell)
    {
        Vector3 worldPos = tilemap.GetCellCenterWorld(cell);
        Collider2D hit = Physics2D.OverlapPoint(worldPos);

        return hit != null && hit.CompareTag("Frog") && hit.gameObject != selectedFrog;
    }

    void SnapToGrid(Vector3Int cell)
    {
        Vector3 snappedPos = tilemap.GetCellCenterWorld(cell);
        cursorObject.transform.position = snappedPos;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (selectedFrog != null && other.CompareTag("Pond"))
        {
            FrogBehavior frog = selectedFrog.GetComponent<FrogBehavior>();
            if (frog != null)
            {
                frog.SetInPond(true); 
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (selectedFrog != null && other.CompareTag("Pond"))
        {
            FrogBehavior frog = selectedFrog.GetComponent<FrogBehavior>();
            if (frog != null)
            {
                frog.SetInPond(false); 
            }
        }
    }
}