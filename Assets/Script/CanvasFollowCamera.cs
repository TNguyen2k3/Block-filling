using UnityEngine;

public class CanvasFollowCamera : MonoBehaviour
{
    [SerializeField] private Transform _cameraTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (_cameraTransform != null)
        {
            transform.position = new Vector3(_cameraTransform.position.x, _cameraTransform.position.y, 2);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
