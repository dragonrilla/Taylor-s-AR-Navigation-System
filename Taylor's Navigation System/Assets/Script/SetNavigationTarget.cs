using UnityEngine;
using System.Collections.Generic;

public class SetNavigationTarget : MonoBehaviour
{
    [Header("Database & Target Setup")]
    public ClassroomDatabase classroomDatabase; // Reference your asset here
    public bool hasValidTarget = false;
    public GameObject navTargetObject;
    public LineRenderer line;
    public bool lineToggle = true;

    public UnityEngine.AI.NavMeshPath path;

    private string lastDestination = "";
    public static SetNavigationTarget Instance; // Singleton instance

    [Header("Target Management")]
    [SerializeField] private List<GameObject> allTargets;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
         HideAllTargets();
        path = new UnityEngine.AI.NavMeshPath();
        line = transform.GetComponent<LineRenderer>();

        //if the Search Input from Main Menu is not empty,
        // then it will take {get} the selected content (button) and make {set} that the selected destination

        // Check selected target from static data
        UpdateNavigationTarget();
    }

    private void HideAllTargets()
    {
        foreach (GameObject target in allTargets)
        {
            if (target != null)
            {
                target.SetActive(false);
            }
        }
    }

    public void UpdateNavigationTarget()
    {
        if (!string.IsNullOrEmpty(NavigationData.SelectedDestination))
        {
            if (NavigationData.SelectedDestination != lastDestination)
            {
                // First, hide the previously active target (if there was one)
                if (navTargetObject != null)
                {
                    navTargetObject.SetActive(false);
                }

                // Find the selected target from our pre-saved list
                navTargetObject = allTargets.Find(t => t.name == NavigationData.SelectedDestination);

                if (navTargetObject != null)
                {
                    // Show ONLY the selected target
                    navTargetObject.SetActive(true);

                    Debug.Log("Successfully located and activated: " + NavigationData.SelectedDestination);
                    lastDestination = NavigationData.SelectedDestination;
                }
                else
                {
                    Debug.LogError("Could not find location in allTargets list: " + NavigationData.SelectedDestination);
                    return;
                }
            }
        }
    }
    void Update()
    {
        // 1. Check if the object references exist
        if (navTargetObject == null)
        {
            return;
        }

        // 2. Print both positions to Console
            Debug.Log($"[DEBUG] Start Pos (Self): {transform.position}");
            Debug.Log($"[DEBUG] Target Pos ({navTargetObject.name}): {navTargetObject.transform.position}");

            // 3. Test if Start position is on NavMesh
            bool isStartOnMesh = UnityEngine.AI.NavMesh.SamplePosition(transform.position, out UnityEngine.AI.NavMeshHit startHit, 1.0f, UnityEngine.AI.NavMesh.AllAreas);
            Debug.Log($"[DEBUG] Start on NavMesh? {isStartOnMesh}");

            // 4. Test if Target position is on NavMesh
            bool isTargetOnMesh = UnityEngine.AI.NavMesh.SamplePosition(navTargetObject.transform.position, out UnityEngine.AI.NavMeshHit targetHit, 1.0f, UnityEngine.AI.NavMesh.AllAreas);
            Debug.Log($"[DEBUG] Target ({navTargetObject.name}) on NavMesh? {isTargetOnMesh}");


        lineToggle = true;


        // Calculate NavMesh Path (Only ONCE per frame)
        bool foundPath = UnityEngine.AI.NavMesh.CalculatePath(transform.position, navTargetObject.transform.position, UnityEngine.AI.NavMesh.AllAreas, path);

        Debug.Log ("Found path: " + foundPath);
        Debug.Log ("Corners: " + path.corners.Length);
        Debug.Log ("Status: " + path.status);
        

        if (foundPath && path.corners.Length > 0)
        {
            line.positionCount = path.corners.Length;
            line.SetPositions(path.corners);
            line.enabled = true;
        }
        else
        {
            // Hide line if path is incomplete or blocked
            line.enabled = false;
        }
    }
}