using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Android;

using Android.BLE;
using Android.BLE.Commands;



public class AndroidPermissionHandler : MonoBehaviour
{
    // Action triggered when all permissions are granted
    public event Action OnPermissionsGranted;

    private void Start()
    {
        #if UNITY_ANDROID && !UNITY_EDITOR
        StartCoroutine(RequestBlePermissions());
        #else
        // If testing in Editor, bypass permission checks
        OnPermissionsGranted?.Invoke();
        #endif
    }

    private IEnumerator RequestBlePermissions()
    {
        int sdkVersion = GetAndroidSdkVersion();

        if (sdkVersion >= 31) // Android 12+
        {
            yield return RequestPermission("android.permission.BLUETOOTH_SCAN");
            yield return RequestPermission("android.permission.BLUETOOTH_CONNECT");
            yield return RequestPermission(Permission.FineLocation);
        }
        else // Android 11 and lower
        {
            yield return RequestPermission(Permission.FineLocation);
            yield return RequestPermission(Permission.CoarseLocation);
        }

        Debug.Log("All BLE & Location permissions checked.");
        OnPermissionsGranted?.Invoke();
    }

    private IEnumerator RequestPermission(string permissionName)
    {
        if (!Permission.HasUserAuthorizedPermission(permissionName))
        {
            Permission.RequestUserPermission(permissionName);

            // Wait until the user responds to the OS pop-up dialog
            while (!Permission.HasUserAuthorizedPermission(permissionName))
            {
                yield return null; // Wait for next frame
            }
        }
    }

    private int GetAndroidSdkVersion()
    {
        using (var versionClass = new AndroidJavaClass("android.os.Build$VERSION"))
        {
            return versionClass.GetStatic<int>("SDK_INT");
        }
    }
}