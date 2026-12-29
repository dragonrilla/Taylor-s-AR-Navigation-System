using UnityEngine;
using TMPro; // Required for TextMesh Pro

public class SetDestinationText : MonoBehaviour
{
    // Drag your TextMeshProUGUI component here in the Inspector
    public TextMeshProUGUI myTextBox; 
    public static SetDestinationText Instance; // Singleton instance

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        myTextBox.text = "Heading to . . .";

        if (!string.IsNullOrEmpty(NavigationData.SelectedDestination))
        {
            AddDestMessage();
        }
    }

    public void AddDestMessage()
    {
        if (myTextBox!=null)
        {
            myTextBox.text = NavigationData.SelectedDestination;
        }      
        
    }
}