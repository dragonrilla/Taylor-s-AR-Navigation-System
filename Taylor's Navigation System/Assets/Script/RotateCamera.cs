using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem; // Added for New Input System
using UnityEngine.InputSystem.EnhancedTouch; 
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch; // Disambiguate Touch

public class RotateCamera : MonoBehaviour, IDragHandler
{
    [Header("Target & Camera")]
    [SerializeField] private Transform targetMapModel;
    [SerializeField] private Camera targetCamera;

    [Header("Orbit Settings")]
    [SerializeField] private float rotationSpeed = 0.2f;

    [Header("Zoom Settings")]
    [SerializeField] private float zoomSpeed = 10f;
    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float maxDistance = 1000f;
    [SerializeField] private float distanceFromTarget = 80f;

    [Header("Clamping Options")]
    [SerializeField] private float minPitch = 10f;
    [SerializeField] private float maxPitch = 180f;

    private float currentYaw = 0f;
    private float currentPitch = 30f;

    // Enable Enhanced Touch for multi-touch gestures
    void OnEnable() => EnhancedTouchSupport.Enable();
    void OnDisable() => EnhancedTouchSupport.Disable();

    void Start()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetMapModel != null && targetCamera != null)
        {
            Vector3 angles = targetCamera.transform.eulerAngles;
            currentYaw = angles.y;
            currentPitch = angles.x;
            UpdateCameraPosition();
        }
    }

    void Update()
    {
        // 1. Pinch Zooming for Mobile (New Input System Enhanced Touch)
        if (Touch.activeTouches.Count == 2)
        {
            var touch0 = Touch.activeTouches[0];
            var touch1 = Touch.activeTouches[1];

            Vector2 touch0PrevPos = touch0.screenPosition - touch0.delta;
            Vector2 touch1PrevPos = touch1.screenPosition - touch1.delta;

            float prevTouchDeltaMag = (touch0PrevPos - touch1PrevPos).magnitude;
            float touchDeltaMag = (touch0.screenPosition - touch1.screenPosition).magnitude;

            float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

            ZoomCamera(deltaMagnitudeDiff * zoomSpeed * 0.05f);
        }

        // 2. Mouse Scroll Zooming for PC testing (New Input System)
        if (Mouse.current != null)
        {
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                // Scroll value in New Input System is usually around +/- 120
                ZoomCamera(-scroll * zoomSpeed * 0.005f); 
            }
        }

        
        // Debug Mouse Scroll in Editor
        if (Mouse.current != null)
        {
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                Debug.Log($"Scroll value detected: {scroll}");
                ZoomCamera(-scroll * zoomSpeed * 0.005f); 
            }
        }

        // Debug Touches
        if (Touch.activeTouches.Count > 0)
        {
            Debug.Log($"Active touches count: {Touch.activeTouches.Count}");
        }

    }

    public void OnDrag(PointerEventData eventData)
    {
        if (Touch.activeTouches.Count > 1) return;
        if (targetMapModel == null || targetCamera == null) return;

        currentYaw += eventData.delta.x * rotationSpeed;
        currentPitch -= eventData.delta.y * rotationSpeed;

        currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);

        UpdateCameraPosition();
    }

    private void ZoomCamera(float zoomAmount)
    {
        distanceFromTarget += zoomAmount;
        distanceFromTarget = Mathf.Clamp(distanceFromTarget, minDistance, maxDistance);

        UpdateCameraPosition();
    }

    private void UpdateCameraPosition()
    {
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0);
        Vector3 position = targetMapModel.position - (rotation * Vector3.forward * distanceFromTarget);

        targetCamera.transform.rotation = rotation;
        targetCamera.transform.position = position;
    }
}