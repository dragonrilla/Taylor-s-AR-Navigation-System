/*using System.Data.Common;
using System.Security;
using UnityEngine;

public class AR_BLEPermissions : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(!Permission.HasUserAuthorizedPermission("android.permissions.BLUETOOTH_SCAN"))
        {
            Permission.RequestUserPermission("andoird.permission.BLUETOOTH_SCAN");
        }

        if(!Permission.HasUserAuthorizedPermission("android.permission.BLUETOOTH_CONNECT"))
        {
            Permission.RequestUserPermission("android.permissions.BLUETOOTH_CONNECT");
        }

        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
*/