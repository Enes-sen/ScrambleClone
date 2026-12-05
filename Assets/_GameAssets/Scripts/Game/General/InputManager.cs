using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager _instance;
    public static InputManager Instance { get { return _instance; } }
    public Vector2 MoveDirection { get{ return GetMoveDirection(); } }
    [Header("Input Bindings")]
    [SerializeField] private KeyCode laserKey = KeyCode.X;
    [SerializeField] private KeyCode laserKeyAlt = KeyCode.Space;
    [SerializeField] private KeyCode rocketKey = KeyCode.Z;
    private void Awake()
    {
        // Implementing the Singleton pattern to ensure only one instance of InputManager exists
        if (_instance != null && _instance != this)
            Destroy(this.gameObject);
        else
            _instance = this;
    }
    private Vector2 GetMoveDirection() =>new(Input.GetAxis(Consts.PlayerStrings.Horizontal), Input.GetAxis(Consts.PlayerStrings.Vertical));

    public bool IsShootingLaser() => Input.GetKeyDown(laserKey) || Input.GetKeyDown(laserKeyAlt);
    public bool IsShootingRocket() => Input.GetKeyDown(rocketKey);
}
