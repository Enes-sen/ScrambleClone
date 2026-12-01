using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BorderCheck : MonoBehaviour
{
    // Reference to the main camera and screen bounds
    Camera _camera;
    [Header("Screen Bounds and Object Buffer")]
    [SerializeField] Vector2 _screenBounds;
    [SerializeField] Vector2 _objectBuffer;

    void Start()
    {
        // Get the main camera and calculate the screen bounds
        _camera = GameObject.FindGameObjectWithTag(Consts.GameStrings.MainCamera).GetComponent<Camera>();
        _screenBounds = _camera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, _camera.transform.position.z));
        _screenBounds.x /= 1.5f;
    }
    void LateUpdate()
    {
        // Clamp the position of the object to stay within the screen bounds
        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, -_screenBounds.x, _screenBounds.x),
            Mathf.Clamp(transform.position.y, -_screenBounds.y + _objectBuffer.y, _screenBounds.y - _objectBuffer.y),
            transform.position.z
        );
    }
}