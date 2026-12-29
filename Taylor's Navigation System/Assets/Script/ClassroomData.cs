using UnityEngine;

[System.Serializable]
public struct ClassroomAnchor
{
    [Tooltip("The BLE Device Name or MAC Address of the Smart TV")]
    public string bleIdentifier;

    [Tooltip("Room Name for debugging/UI")]
    public string roomName;

    [Tooltip("The exact position of this TV/Beacon on your 3D Map")]
    public Vector3 mapPosition;

    [Tooltip("Optional: Rotation offset if you want to align orientation")]
    public Vector3 mapRotation;
}

[CreateAssetMenu(fileName = "ClassroomDatabase", menuName = "AR Navigation/Classroom Database")]
public class ClassroomDatabase : ScriptableObject
{
    public ClassroomAnchor[] classrooms;

    public bool TryGetClassroomByName(string bleId, out ClassroomAnchor foundAnchor)
    {
        foreach (var anchor in classrooms)
        {
            if (anchor.bleIdentifier.Equals(bleId, System.StringComparison.OrdinalIgnoreCase))
            {
                foundAnchor = anchor;
                return true;
            }
        }
        foundAnchor = default;
        return false;
    }
}