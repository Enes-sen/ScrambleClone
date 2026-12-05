using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour,IMoveable,IPlayer,IDestroyable
{
    [SerializeField] private PlayerFieldsSO _playerFields;
    private ShootSystemController _shootSystem;
    private Rigidbody2D _rb2D;
    private int _playerHp;
    private bool _isDied;
    public bool IsDied => _isDied;
    [SerializeField] private Animator _playerAnimationController;

    public int PlayerHp => _playerHp;

    public bool ISDied => _isDied;

    void Awake()
    {
        // Get the Rigidbody2D component attached to the player
        _rb2D = GetComponent<Rigidbody2D>();
        _shootSystem = GetComponent<ShootSystemController>();
        _playerHp = _playerFields.MaxHealth;
        _isDied = false;
    }

    // Update is called once per frame
    void Update()
    {
        var dir = transform.right * InputManager.Instance.MoveDirection.x + transform.up * InputManager.Instance.MoveDirection.y;
        _rb2D.gravityScale = UiManager.Instance.GetFuelAmount >0.0f?0f:1f;
        if(_isDied|| UiManager.Instance.GetFuelAmount <=0.0f) return;
        // Calculate the movement direction based on input
        if(InputManager.Instance.MoveDirection != Vector2.zero)
        {
            Move(dir);
        }
        else
        {
            _rb2D.velocity = Vector2.zero;
        }
        if (InputManager.Instance.IsShootingLaser())
        {
            SfxManager.Instance.Playsfx(_playerFields.PlayerSoundsSfx[2],transform.position);
            _shootSystem.Shoot(ShootType.Laser, Vector2.right, _playerFields.LaserForce*Time.deltaTime);
        }
        if (InputManager.Instance.IsShootingRocket())
        {
            SfxManager.Instance.Playsfx(_playerFields.PlayerSoundsSfx[1],transform.position);
            _shootSystem.Shoot(ShootType.Missile, Vector2.right, _playerFields.MissileForce*Time.deltaTime);
        }
    }
     public void Move( Vector2 mDir)
    {
        // Move the player using Rigidbody2D.MovePosition for smooth movement
        _rb2D.MovePosition(_rb2D.position + mDir * _playerFields.Speed * Time.fixedDeltaTime);
    }

    public void Destroy()
    {
        if(_playerHp > 0)
        {   
            UiManager.Instance.UpdateLives(_playerHp);
            _playerHp-=1;
            SfxManager.Instance.Playsfx(_playerFields.PlayerSoundsSfx[0],transform.position);
        }
        else
        {
            _playerHp = 0;
            _playerAnimationController.SetTrigger(Consts.PlayerStrings.PlayerDestroyed);
            _isDied = true;
            SfxManager.Instance.Playsfx(_playerFields.PlayerSoundsSfx[0],transform.position);
            StartCoroutine(PlayAndDie(0.8f));
        }
        
    }

    private IEnumerator PlayAndDie(float time)
    {
        yield return new WaitForSeconds(time);
        SceneManager.LoadScene(Consts.SceneNames.MenuScene);
    }
}