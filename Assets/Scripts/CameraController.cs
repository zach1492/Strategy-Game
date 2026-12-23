using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Runtime.InteropServices;

public class CameraController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float dragSensitivity = 0.002f;
    public float zoomSpeed = 5f;
    public float zoomAffectFactor = 5f;
    public float damping = 8f;

    private Vector3 previousMousePosition;
    private Vector3 velocity;

    // --- Drag Threshold ---
    private bool isDragging = false;
    private Vector3 dragStartMousePosition;
    private Vector2 dragStartTouchPosition;
    public float dragThresholdDesktop = 10f;  // pixels on desktop
    public float dragThresholdMobile = 20f;   // pixels on mobile (fingers are less precise)
    private float dragThreshold;

    // Cameras
    public Camera mainCamera;
    public Camera childCamera;
    public Camera additionalCamera1;
    public Camera additionalCamera2;
    public Camera additionalCamera3;

    // --- Map Bounds ---
    private float minX, maxX, minZ, maxZ;
    private float hexWidth = 1.732f;
    private float hexHeight = 2f;

    // --- Platform ---
    private bool isMobile = false;
    public bool forceMobileInEditor = false;

    [DllImport("__Internal")]
    private static extern bool IsMobileBrowser();

    public void SetMapBounds(int width, int height)
    {
        maxZ = (height - 1) * (hexHeight * 0.75f) + 10;
        maxX = (width - 1) * hexWidth + hexWidth / 2f + 10;
        minX = -10f;
        minZ = -10f;
    }

    void Start()
    {
        ApplyCullingMasks();
        DetectPlatform();
        ApplyPlatformSettings();
    }

    void DetectPlatform()
    {
        isMobile = false;

#if UNITY_EDITOR
        isMobile = forceMobileInEditor;
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
        try
        {
            isMobile = IsMobileBrowser();
        }
        catch
        {
            isMobile = false;
        }
#endif
    }

    void ApplyPlatformSettings()
    {
        if (isMobile)
        {
            dragSensitivity = 0.004f;
            moveSpeed = 2f;
            damping = 15f;
            dragThreshold = dragThresholdMobile;
        }
        else
        {

            dragSensitivity = 0.002f;
            moveSpeed = 5f;
            damping = 8f;
            dragThreshold = dragThresholdDesktop;
        
        }
    }

    void ApplyCullingMasks()
    {
        mainCamera.cullingMask = LayerMask.GetMask("Default");
        childCamera.cullingMask = LayerMask.GetMask("MainLayer");
        additionalCamera1.cullingMask = LayerMask.GetMask("UILayer");
        additionalCamera2.cullingMask = LayerMask.GetMask("TroopLayer");
        additionalCamera3.cullingMask = LayerMask.GetMask("nLayer");
    }

    void Update()
    {
        if (!IsPointerOverUI())
        {
            HandleMouseInput();
            HandleTouchInput();
        }

        // Apply momentum
        transform.Translate(velocity * Time.deltaTime, Space.World);

        // Damping
        velocity = Vector3.Lerp(velocity, Vector3.zero, damping * Time.deltaTime);

        ClampCamera();
    }

    // --------------------- MOUSE INPUT ---------------------
    void HandleMouseInput()
    {
        // Record where the click started
        if (Input.GetMouseButtonDown(0))
        {
            dragStartMousePosition = Input.mousePosition;
            isDragging = false;
        }

        if (Input.GetMouseButton(0))
        {
            // Check if we've travelled far enough from the click origin to count as a drag
            if (!isDragging)
            {
                float distFromStart = (Input.mousePosition - dragStartMousePosition).magnitude;
                if (distFromStart >= dragThreshold)
                {
                    isDragging = true;
                    // Snap previousMousePosition so we don't get a big jump on drag start
                    previousMousePosition = Input.mousePosition;
                }
            }

            if (isDragging)
            {
                Vector3 delta = Input.mousePosition - previousMousePosition;

                if (delta.sqrMagnitude > 0.5f)
                {
                    float zoomFactor = mainCamera.orthographicSize * zoomAffectFactor;

                    Vector3 impulse = new Vector3(
                        -delta.x * dragSensitivity * zoomFactor,
                        0,
                        -delta.y * dragSensitivity * zoomFactor
                    );

                    velocity += impulse * moveSpeed;
                }
            }
        }

        // Reset drag state on release
        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        previousMousePosition = Input.mousePosition;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        AdjustZoom(-scroll * zoomSpeed);
    }

    // --------------------- TOUCH INPUT ---------------------
    void HandleTouchInput()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            // Record where the touch started
            if (touch.phase == TouchPhase.Began)
            {
                dragStartTouchPosition = touch.position;
                isDragging = false;
            }

            if (touch.phase == TouchPhase.Moved)
            {
                // Check if finger has travelled far enough to count as a drag
                if (!isDragging)
                {
                    float distFromStart = (touch.position - dragStartTouchPosition).magnitude;
                    if (distFromStart >= dragThreshold)
                    {
                        isDragging = true;
                    }
                }

                if (isDragging)
                {
                    Vector2 delta = touch.deltaPosition;

                    if (delta.sqrMagnitude > 1f)
                    {
                        float zoomFactor = mainCamera.orthographicSize * zoomAffectFactor;

                        Vector3 impulse = new Vector3(
                            -delta.x * dragSensitivity * zoomFactor,
                            0,
                            -delta.y * dragSensitivity * zoomFactor
                        );

                        velocity += impulse * moveSpeed;
                    }
                }
            }

            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                isDragging = false;
            }
        }

        if (Input.touchCount == 2)
        {
            Touch a = Input.GetTouch(0);
            Touch b = Input.GetTouch(1);

            if (a.phase == TouchPhase.Moved || b.phase == TouchPhase.Moved)
            {
                float prevMag = (a.position - a.deltaPosition - (b.position - b.deltaPosition)).magnitude;
                float newMag  = (a.position - b.position).magnitude;

                float diff = prevMag - newMag;
                AdjustZoom(diff * zoomSpeed * Time.deltaTime);
            }
        }
    }

    // --------------------- UI CHECK ---------------------
    bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;

        if (Input.touchCount > 0)
        {
            return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
        }

        return EventSystem.current.IsPointerOverGameObject();
    }

    // --------------------- ZOOM ---------------------
    void AdjustZoom(float deltaZoom)
    {
        float newSize = Mathf.Clamp(mainCamera.orthographicSize + deltaZoom, 2f, 20f);

        mainCamera.orthographicSize = newSize;
        childCamera.orthographicSize = newSize;
        additionalCamera1.orthographicSize = newSize;
        additionalCamera2.orthographicSize = newSize;
        additionalCamera3.orthographicSize = newSize;
    }

    // --------------------- CLAMP ---------------------
    void ClampCamera()
    {
        float camHeight = mainCamera.orthographicSize;
        float camWidth = camHeight * mainCamera.aspect;

        float clampedX = Mathf.Clamp(transform.position.x, minX + camWidth, maxX - camWidth);
        float clampedZ = Mathf.Clamp(transform.position.z, minZ + camHeight, maxZ - camHeight);

        transform.position = new Vector3(clampedX, transform.position.y, clampedZ);

        // Kill velocity when hitting bounds
        if (transform.position.x != clampedX) velocity.x = 0;
        if (transform.position.z != clampedZ) velocity.z = 0;
    }

    // --------------------- FOCUS ---------------------
    public void FocusOnCapital(Tile capitalTile)
    {
        velocity = Vector3.zero;

        Vector3 pos = new Vector3(
            capitalTile.x * hexWidth,
            transform.position.y,
            capitalTile.y * (hexHeight * 0.75f)
        );

        transform.position = pos;
        ClampCamera();
    }
}