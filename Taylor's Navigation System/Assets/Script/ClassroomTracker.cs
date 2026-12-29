using UnityEngine;
using System.Collections;
using Android.BLE;
using Android.BLE.Commands;
using UnityEngine.Android;
using UnityEngine.AI;

public class ClassroomTracker : MonoBehaviour
{
    [Header("Database Reference")]
    public ClassroomDatabase classroomDatabase;

    [Header("AR & Navigation References")]
    [Tooltip("The parent object holding your 3D Map or AR Session Origin.")]
    public Transform arMapOrigin;

    [Tooltip("The main AR Camera tracking the phone.")]
    public Transform arCamera;

    [Tooltip("Your NavMeshAgent component attached to the player.")]
    public NavMeshAgent navMeshAgent;

    [Tooltip("Your LineRenderer component drawing the navigation path.")]
    public LineRenderer lineRenderer;

    [Header("BLE Scan Settings")]
    [Tooltip("Minimum RSSI (signal strength) to consider the player 'close' to the TV.")]
    public int minSignalStrength = -100;

    [Tooltip("Seconds to wait before allowing another position reset.")]
    public float resetCooldown = 5.0f;

    private float lastResetTime = -999f;

    private void Awake()
    {
        // Auto-load database from Resources folder if not manually assigned
        if (classroomDatabase == null)
        {
            classroomDatabase = Resources.Load<ClassroomDatabase>("ClassroomDatabase");
            if (classroomDatabase != null)
            {
                Debug.Log("[ClassroomTracker] Successfully auto-loaded ClassroomDatabase from Resources!");
            }
            else
            {
                Debug.LogError("[ClassroomTracker] Could NOT find 'ClassroomDatabase' in Assets/Resources/ folder!");
            }
        }
    }

    public void ProcessScannedDevice(string deviceAddress, string deviceName, int rssi)
    {
        if (Time.time - lastResetTime < resetCooldown) return;

        string identifier = !string.IsNullOrEmpty(deviceName) ? deviceName : deviceAddress;

        if (classroomDatabase != null && classroomDatabase.TryGetClassroomByName(identifier, out ClassroomAnchor foundClassroom))
        {
            if (rssi >= minSignalStrength)
            {
                lastResetTime = Time.time;
                Debug.Log($"[ClassroomTracker] Detected Room: {foundClassroom.roomName} | RSSI: {rssi} dBm");
                
                OnClassroomDetected(foundClassroom);
            }
        }
    }

    private void OnClassroomDetected(ClassroomAnchor anchor)
    {
        if (arMapOrigin == null || arCamera == null)
        {
            Debug.LogWarning("[ClassroomTracker] AR Map Origin or AR Camera reference is missing!");
            return;
        }

        // Calculate offset to align world origin
        Vector3 cameraOffset = arCamera.position - arMapOrigin.position;
        Vector3 targetWorldPos = anchor.mapPosition;

        // Shift AR Map Origin so camera matches target position
        arMapOrigin.position = targetWorldPos - cameraOffset;

        // Warp NavMeshAgent and update route
        if (navMeshAgent != null)
        {
            navMeshAgent.Warp(targetWorldPos);
            UpdateNavigationPath();
        }

        Debug.Log($"[ClassroomTracker] Re-tracked to {anchor.roomName} at map position: {anchor.mapPosition}");
    }

    private void UpdateNavigationPath()
    {
        if (navMeshAgent == null || lineRenderer == null) return;

        if (navMeshAgent.hasPath)
        {
            NavMeshPath path = navMeshAgent.path;
            lineRenderer.positionCount = path.corners.Length;
            lineRenderer.SetPositions(path.corners);
        }
    }
}