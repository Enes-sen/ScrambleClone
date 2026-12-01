using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootSystemController : MonoBehaviour, IShootable
{
    [Header("Shoot Prefabs")]
    [SerializeField]private GameObject laserPrefab;
    [SerializeField]private GameObject missilePrefab;
    [Header("Shoot Settings")]
    [SerializeField]private Transform laserSpawnPoint;
    [SerializeField]private Transform missileSpawnPoint;
    public void Shoot(ShootType shootType, Vector2 direction, float force)
    {
        switch (shootType)
        {
            case ShootType.Laser:
                ShootLaser(direction, force);
                break;
            case ShootType.Missile:
                ShootMissile(direction, force);
                break;
            default:
                Debug.LogWarning("Unknown shoot type: " + shootType);
                break;
        }
    }

    private void ShootMissile(Vector2 direction, float force)
    {
        GameObject missile = Instantiate(missilePrefab, missileSpawnPoint.position, Quaternion.identity);
        Rigidbody2D rb = missile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.AddForce(direction.normalized * force, ForceMode2D.Impulse);
        }
    }

    private void ShootLaser(Vector2 direction, float force)
    {
        GameObject laser = Instantiate(laserPrefab, laserSpawnPoint.position, Quaternion.identity);
        Rigidbody2D rb = laser.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.AddForce(direction.normalized * force, ForceMode2D.Impulse);
        }
    }
}
