using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    [SerializeField] string _currSceneName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (_currSceneName == "Home") GameEffects.Instance.PlayBgmMenu();
        else if (_currSceneName == "Ingame") GameEffects.Instance.PlayBgmIngame();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
