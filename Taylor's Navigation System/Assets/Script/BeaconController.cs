using UnityEngine;
using System;
using Android.BLE;
using Android.BLE.Commands;

using UnityEngine.Android;


public class BeaconController : MonoBehaviour
{
    [Header("Permission Reference")]
    [SerializeField] private AndroidPermissionHandler permissionHandler;

    private BleAdapter bleAdapter;
    public ClassroomTracker classroomTracker;

    private void Awake()
    {
        if (permissionHandler != null)
        {
            permissionHandler.OnPermissionsGranted += OnPermissionsReady;
        }
    }

    private void OnDestroy()
    {
        if (permissionHandler != null)
        {
            permissionHandler.OnPermissionsGranted -= OnPermissionsReady;
        }

        // Safe unsubscription from BleAdapter events
        if (bleAdapter != null)
        {
            bleAdapter.OnMessageReceived -= OnBleMessageReceived;
        }
    }

    private void OnPermissionsReady()
    {
        Debug.Log("Permissions confirmed! Initializing BleManager...");

        // 1. Initialize the BleManager singleton
        BleManager.Instance.Initialize();

        // 2. Find the BleAdapter instance automatically created by BleManager
        bleAdapter = FindObjectOfType<BleAdapter>();

        if (bleAdapter != null)
        {
            bleAdapter.OnMessageReceived += OnBleMessageReceived;
            Debug.Log("Successfully subscribed to BleAdapter events!");
        }
        else
        {
            Debug.LogError("BleAdapter not found in the scene!");
            return;
        }

        // 3. Queue the BLE discovery command
        StartBleScan();
    }

    public void StartBleScan()
    {
        Debug.Log("Queueing DiscoverDevices command to BleManager...");

        // Uses the exact command class from your Commands folder
        BleManager.Instance.QueueCommand(new DiscoverDevices());
    }

    /*private*/ void OnBleMessageReceived(BleObject device)
{
    if (device == null) return;

    Debug.Log($"BLE Device Discovered -> Name: {device.Name} | Address: {device.Device}");

    // Pass scanned device info to ClassroomTracker
    if (classroomTracker != null)
    {
        classroomTracker.ProcessScannedDevice(device.Device, device.Name, 0); // 0 is RSSI
    }

    if (!string.IsNullOrEmpty(device.Base64Message))
    {
        try
        {
            byte[] rawData = Convert.FromBase64String(device.Base64Message);
            ParseBeaconData(rawData);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Failed to decode Base64Message: {ex.Message}");
        }
    }
}

    private void ParseBeaconData(byte[] rawData)
    {
        // Check for standard iBeacon advertisement payload length (25+ bytes)
        if (rawData != null && rawData.Length >= 25)
        {
            // Extract Major (Bytes 18 & 19)
            ushort major = (ushort)((rawData[18] << 8) | rawData[19]);

            // Extract Minor (Bytes 20 & 21)
            ushort minor = (ushort)((rawData[20] << 8) | rawData[21]);

            Debug.Log($"Detected iBeacon -> Major: {major}, Minor: {minor}");

            // TODO: Match Major & Minor to your floor plan nodes for AR alignment!
        }
    }
}