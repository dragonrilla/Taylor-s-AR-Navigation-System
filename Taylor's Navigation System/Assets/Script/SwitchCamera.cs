using UnityEngine;

public class SwitchCamera : MonoBehaviour
{
    // Change these from GameObject to Camera components
    public Camera Camera_AR;
    public Camera Camera_2D;
    public Camera Camera_3D;

    public void Cam_1() // Show AR Camera
    {
        SetCameraPriority(Camera_AR, Camera_2D, Camera_3D);
    }

    public void Cam_2() // Show 2D Camera
    {
        SetCameraPriority(Camera_2D, Camera_AR, Camera_3D);
    }

    public void Cam_3() // Show 3D Camera
    {
        SetCameraPriority(Camera_3D, Camera_AR, Camera_2D);
    }

    private void SetCameraPriority(Camera activeCam, Camera inactiveCam1, Camera inactiveCam2)
    {
        // High depth (1) brings this camera to the front
        if (activeCam != null) activeCam.depth = 1; 

        // Low depth (0) puts these cameras in the background
        if (inactiveCam1 != null) inactiveCam1.depth = 0;
        if (inactiveCam2 != null) inactiveCam2.depth = 0;
    }
}

/*using UnityEngine;

public class SwitchCamera : MonoBehaviour
{

    public GameObject Camera_AR;
    public GameObject Camera_2D;
    public GameObject Camera_3D;
    public int Manager;
   

    public void Cam_1()
    {
        Camera_AR.SetActive(true);
        Camera_2D.SetActive(false);
        Camera_3D.SetActive(false);
    }

    public void Cam_2()
    {
        Camera_AR.SetActive(false);
        Camera_2D.SetActive(true);
        Camera_3D.SetActive(false);
    }

    public void Cam_3()
    {
        Camera_AR.SetActive(false);
        Camera_2D.SetActive(false);
        Camera_3D.SetActive(true);
    }

    private void SetCameraState(Camera cam, bool isActive)
    {
        if (cam != null)
        {
            cam.enabled = isActive;
            
            // Also toggle the AudioListener if it exists on the camera
            AudioListener listener = cam.GetComponent<AudioListener>();
            if (listener != null)
            {
                listener.enabled = isActive;
            }
        }
    }
}*/
