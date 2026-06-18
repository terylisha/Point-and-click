using UnityEngine;

public class Buttons : MonoBehaviour
{
    [Header("Drag the object with InteractionController here")]
    public Interact mainController;

    [Header("What is this object? (Check ONE box)")]
    public bool isButton1;
    public bool isButton2;
    public bool isAntene1;
    public bool isAntene2;
    public bool isCable;
    public bool isPress;
    public bool isPull;

    [Header("Hover Visuals (Optional)")]
    public SpriteRenderer myRenderer;
    public Sprite outlinedSprite;
    private Sprite normalSprite;

    [Header("Dragging Logic")]
    public bool isDraggableToLeft;
    public float pullThreshold = 1.5f;
    public bool isFreeDrag; // NEW: For picking up dropped items!

    private Vector3 originalScale;
    public Vector3 startPosition; // CHANGED: The Brain needs to see this now!
    private bool hasTriggeredPull = false;
    private Vector3 mouseOffset;

    void Start()
    {
        originalScale = transform.localScale;
        startPosition = transform.position;
        if (myRenderer != null) normalSprite = myRenderer.sprite;
    }

    void OnMouseEnter()
    {
        if (myRenderer != null && outlinedSprite != null) myRenderer.sprite = outlinedSprite;
        else transform.localScale = originalScale * 1.1f;
    }

    void OnMouseExit()
    {
        if (myRenderer != null && normalSprite != null) myRenderer.sprite = normalSprite;
        transform.localScale = originalScale;
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    void OnMouseDown()
    {
        if (mainController == null) return;

        if (isDraggableToLeft || isFreeDrag)
        {
            mouseOffset = transform.position - GetMouseWorldPos();

            // NEW: If we pick up a falling object, pause gravity so it doesn't fight the mouse!
            if (isFreeDrag)
            {
                Rigidbody2D rb = GetComponent<Rigidbody2D>();
                if (rb != null) rb.simulated = false;
            }
        }

        // Normal clicks (Only trigger if NOT free dragging, so it doesn't fall off again while holding it)
        if (!isFreeDrag)
        {
            if (isButton2) mainController.OnClickButton2();
            if (isAntene1) mainController.OnClickAntene1();
            if (isAntene2) mainController.OnClickAntene2();
            if (isCable) mainController.OnClickCable();
            if (isPress) mainController.OnClickPressButton();
        }

        if (isPull && !isDraggableToLeft) mainController.OnClickPullCord();
    }

    void OnMouseDrag()
    {
        if (isButton1 && mainController != null)
        {
            mainController.OnDragButton1();
            return;
        }

        // --- NEW: FREE DRAG ANYWHERE ---
        if (isFreeDrag)
        {
            Vector3 targetPos = GetMouseWorldPos() + mouseOffset;
            transform.position = new Vector3(targetPos.x, targetPos.y, transform.position.z);
            return; // Stop here so it doesn't do the pull cord logic!
        }

        if (!isDraggableToLeft) return;

        Vector3 pullTargetPos = GetMouseWorldPos() + mouseOffset;
        float clampedX = Mathf.Clamp(pullTargetPos.x, startPosition.x - pullThreshold, startPosition.x);
        transform.position = new Vector3(clampedX, startPosition.y, transform.position.z);

        if (startPosition.x - transform.position.x >= pullThreshold && !hasTriggeredPull)
        {
            hasTriggeredPull = true;
            if (mainController != null && isPull) mainController.OnClickPullCord();
        }
    }

    void OnMouseUp()
    {
        // --- NEW: LET GO OF FREE DRAG ITEM ---
        if (isFreeDrag && isAntene2 && mainController != null)
        {
            mainController.OnReleaseAntene2(gameObject);
            return;
        }

        if (!isDraggableToLeft) return;

        transform.position = startPosition;
        hasTriggeredPull = false;
    }
}