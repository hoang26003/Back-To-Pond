using UnityEngine;
using UnityEngine.InputSystem;

public class SwipeInputHandler : MonoBehaviour
{
    public CursorManager cursorManager;
    public float swipeThreshold = 50f;

    private Vector2 startTouchPosition;
    private Vector2 endTouchPosition;
    private bool swipeHandled = false;

    void Update()
    {
        if (cursorManager == null) return;

        if (Touchscreen.current == null)
        {
            Debug.LogWarning("Touchscreen.current is null — có thể chưa bật Input System mới?");
            return;
        }

        var touch = Touchscreen.current.primaryTouch;
        var phase = touch.phase.ReadValue();
        var position = touch.position.ReadValue();

        if (phase == UnityEngine.InputSystem.TouchPhase.Began)
        {
            startTouchPosition = position;
            swipeHandled = false;
        }
        else if (phase == UnityEngine.InputSystem.TouchPhase.Moved && !swipeHandled)
        {
            endTouchPosition = position;
            Vector2 delta = endTouchPosition - startTouchPosition;

            if (delta.magnitude > swipeThreshold)
            {
                DetectSwipe(delta);
                swipeHandled = true;
            }
        }
        else if (phase == UnityEngine.InputSystem.TouchPhase.Ended && !swipeHandled)
        {
            endTouchPosition = position;
            DetectSwipe(endTouchPosition - startTouchPosition);
            swipeHandled = true;
        }
    }

    void DetectSwipe(Vector2 delta)
    {
        if (delta.magnitude < swipeThreshold) return;

        Vector3Int direction = Vector3Int.zero;

        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            direction.x = Mathf.RoundToInt(Mathf.Sign(delta.x));
        else
            direction.y = Mathf.RoundToInt(Mathf.Sign(delta.y));

        cursorManager.MoveCursor(direction);
    }
}
