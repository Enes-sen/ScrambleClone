using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IShootable
{
    void Shoot(ShootType shootType, Vector2 direction, float force);
}
