using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject _resultBG;
    [SerializeField] private Sprite _winSprite;
    [SerializeField] private Sprite _loseSprite;
    [SerializeField] private Button _goIngameButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (PlayerPrefs.HasKey("Result"))
        {
            string result = PlayerPrefs.GetString("Result");
            if (result == "Win")
            {
                _resultBG.GetComponent<Image>().sprite = _winSprite;
                _goIngameButton.gameObject.transform.GetChild(0).GetComponent<TMP_Text>().text = "Next Level";
                GameEffects.Instance.PlayWinSfx();  
            }
            else if (result == "Lose")
            {
                _resultBG.GetComponent<Image>().sprite = _loseSprite;
                _goIngameButton.gameObject.transform.GetChild(0).GetComponent<TMP_Text>().text = "Retry";
                GameEffects.Instance.PlayLoseSfx();
            }
            else
            {
                Debug.LogWarning("Unknown result value in PlayerPrefs.");
            }
        }
        else
        {
            Debug.LogWarning("No result found in PlayerPrefs.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
