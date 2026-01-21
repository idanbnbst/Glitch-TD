using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooter : MonoBehaviour
{
    [SerializeField] Projectile projectilePrefab;
    [SerializeField] Transform gun;
    enum Direction { Right, Left };
    [SerializeField] Direction projectileDirection;

    public void Shoot()
    {
        Projectile proj = Instantiate(projectilePrefab, gun.position, Quaternion.identity);
        proj.transform.parent = gun;
        proj.SetDirection(projectileDirection.ToString());
    }
}
