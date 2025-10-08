using UnityEngine;

public class CurrentLevelDisplay : MonoBehaviour
{
    int _currentLevel;
    [SerializeField] TMPro.TMP_Text _levelText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (PlayerPrefs.HasKey("CurrentLevel")) _currentLevel = PlayerPrefs.GetInt("CurrentLevel");
        else _currentLevel = 1; // Initialize the current level
        _levelText.text += _currentLevel.ToString();
        PlayerPrefs.SetInt("CurrentLevel", _currentLevel);
        PlayerPrefs.Save();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
