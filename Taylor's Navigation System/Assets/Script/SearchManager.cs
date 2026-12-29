using UnityEngine;
using TMPro;

public class SearchManager : MonoBehaviour
{

    public GameObject ContentHolder;
    public GameObject[] Element;
    public GameObject SearchBar;
    public int totalElements;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        totalElements = ContentHolder.transform.childCount;

        Element = new GameObject[totalElements];

        for (int i = 0; i < totalElements; i++)
        {
            Element[i] = ContentHolder.transform.GetChild(i).gameObject;
        }
    }

    public void Search ()
    {
        string SearchText = SearchBar.GetComponent<TMP_InputField>().text.ToLower();


        foreach(GameObject ele in Element)
        {

            string elementText = ele.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text.ToLower();

            if(elementText.Contains (SearchText))
            {
                //if true, the element content is shown. Everything else is hidden
                    ele.SetActive(true);
                }

            else
            {
                ele.SetActive(false);
            }
        }
    }
}
