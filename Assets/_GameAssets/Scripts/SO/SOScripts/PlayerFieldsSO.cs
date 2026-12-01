using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerFieldsSO", menuName = "SO/PlayerFieldsSO")]
public class PlayerFieldsSO : ScriptableObject
{
    #region Settings
    // Serialized Fields
    [Header("Player Base Fields")]
    [SerializeField] private int _speed;
    [SerializeField] private int _maxHealth;
    [SerializeField] private int _laserForce;
    [SerializeField] private int _missileForce;
    [Header("Player Sfx Settings")]
    [SerializeField] private AudioClip[] _playerSoundsSfx;
    #endregion
    #region Getters
    public int Speed => _speed;
    public int MaxHealth => _maxHealth;
    public AudioClip[] PlayerSoundsSfx => _playerSoundsSfx;
    public int LaserForce => _laserForce;
    public int MissileForce => _missileForce;
    #endregion
}
