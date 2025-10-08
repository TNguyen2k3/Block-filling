using UnityEngine;

public class LoadScene : MonoBehaviour
{
    [SerializeField] private string _sceneName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void OnButtonClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(_sceneName);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
