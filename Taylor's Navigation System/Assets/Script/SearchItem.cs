using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class SearchItem : MonoBehaviour
{
    private Button button;
    private string lastDestination = "";
    private string destinationName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button = GetComponent<Button>();

        // OnClick Event Listener
        if (button != null)
        {
            button.onClick.AddListener(OnItemClicked);
            Debug.Log("Button Listener triggered.");
        }
        
    }

    public void OnItemClicked()
    {
        Debug.Log ("OnItemClick() triggered");

        TMP_Text button_text = GetComponentInChildren<TextMeshProUGUI>();


        if (button_text != null)
        {
            destinationName = button_text.text;
        }
        else
        {
             Debug.Log($"Object name: {gameObject.name} | Child count: {transform.childCount}");
        }

    
        if (string.IsNullOrEmpty(destinationName))
        {
            Debug.LogWarning ("Clicked item has no text!");
            return;

        }

        NavigationData.SelectedDestination = destinationName;
        Debug.Log($"[DEBUG] Button clicked. Storing text: '{destinationName}' | Length: {destinationName.Length}");
        

        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "TNS_MainMenu")
        {
            SceneManager.LoadScene("TNS_ARNavigationScene");
            Debug.Log("Load scene triggered");
        }
        else
        {
            //Notify Search Manager to update view with new destination
            Debug.Log($"Already in Test scene. Updated destination to: {destinationName}");
            SetNavigationTarget.Instance.UpdateNavigationTarget();
            SetDestinationText.Instance.AddDestMessage();
        }
       
    }

    // Update is called once per frame
    void Update()
    {
    }
}
