using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    [SerializeField] private List<Target> _levelTarget;
    [SerializeField] private GameObject _cubePrefab;
    [SerializeField] private List<GameObject> _targetCubes;
    private int _completedTargets = 0;      // số mục tiêu đã hoàn thành
    
    void OnDisable()
    {
        GameManager.Instance.UpdateTargets -= UpdateTargets;
    }
    void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.UpdateTargets += UpdateTargets;
        else
            Debug.LogWarning("GameManager chưa khởi tạo khi LevelController bật lên.");
        if (GameManager.Instance.LevelData == null)
        {
            SceneManager.LoadScene("FinishAllLevels");
            return;
        }
        _levelTarget = GameManager.Instance.LevelData.LevelTarget.Select(t => t.Clone()).ToList();
        for (int i = 0; i < _levelTarget.Count; i++)
        {
            Debug.Log($"Target {i}: Color={_levelTarget[i].BlockColor}, Number={_levelTarget[i].Number}");
            GameObject cube = Instantiate(_cubePrefab, new Vector3(i * 2.0f + 1, GameManager.Instance.LevelData.gridSize.y * 2.1f + 2, 0), Quaternion.identity);
            cube.GetComponent<Renderer>().material.color = ColorPool.allColors[_levelTarget[i].BlockColor];
            cube.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = _levelTarget[i].Number.ToString(); // get TMP_Text component
            cube.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().color = Color.white - ColorPool.allColors[_levelTarget[i].BlockColor] + new Color(0, 0, 0, 1); // get TMP_Text color
            _targetCubes.Add(cube);
        }
    }


    void UpdateTargets(JellySubShape sub)
    {
        for (int i = 0; i < _levelTarget.Count; i++)
        {
            if (ColorPool.allColors[_levelTarget[i].BlockColor] == sub.ShapeColor)
            {
                if (_levelTarget[i].Number > 0)
                {
                    _levelTarget[i].Number--;
                    _targetCubes[i].transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = _levelTarget[i].Number.ToString(); // get TMP_Text component
                    Debug.Log($"Updated Target {i}: Color={_levelTarget[i].BlockColor}, Number={_levelTarget[i].Number}");
                    if (_levelTarget[i].Number <= 0)
                    {
                        Debug.Log($"Target {i} completed!");
                        _completedTargets++;
                        if (_completedTargets >= _levelTarget.Count)
                        {
                            Debug.Log("All targets completed! Level finished!");
                            // You can add more logic here for when the level is finished
                            PlayerPrefs.SetString("Result", "Win");
                            PlayerPrefs.SetInt("CurrentLevel", PlayerPrefs.GetInt("CurrentLevel", 1) + 1);
                            PlayerPrefs.Save();
                            SceneManager.LoadScene("FinishLevel");
                        }
                        // You can add more logic here for when a target is completed
                    }
                    break;
                }
            }
        }
        // Thiết lập grid dựa trên dữ liệu level

    }
}