using UnityEngine;

public class ResetYourProgress : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void OnButtonClicked()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("All player prefs deleted.");
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
