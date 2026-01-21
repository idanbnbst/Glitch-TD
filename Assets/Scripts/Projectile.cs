using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    enum Direction { Right, Left };
    Direction direction;
    [SerializeField]
    float axisVelocity = 1f, rotationSpeed = 100f;
    [SerializeField] bool isPenetrable;
    DamageDealer dealer;
    [SerializeField] ParticleSystem impactEffect;

    void Start()
    {
        dealer = GetComponent<DamageDealer>();
    }
    void Update()
    {
        Project();
    }

    public void SetDirection(string newDirection)
    {
        if (newDirection.Equals("Left"))
            direction = Direction.Left;
        else if (newDirection.Equals("Right"))
            direction = Direction.Right;
    }

    void Project()
    {
        if (direction == Direction.Left)
        {
            transform.Translate(Vector2.left * axisVelocity * Time.deltaTime, Space.World);
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime, Space.Self);
        }
        else if (direction == Direction.Right)
        {
            transform.Translate(Vector2.right * axisVelocity * Time.deltaTime, Space.World);
            transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime, Space.Self);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Health otherHealth = other.GetComponent<Health>();
        if (!otherHealth ||
            otherHealth.IsFriendlyFire(gameObject) || otherHealth.HasMutualParent(gameObject))
            return;

        otherHealth.TakeDamage(dealer.Damage);
        PlayImpactVFX(other.transform);

        if (!isPenetrable)
            Destroy(gameObject);
    }

    void PlayImpactVFX(Transform t)
    {
        if (impactEffect)
        {
            Instantiate(impactEffect, t.position, Quaternion.identity);
            // ParticleSystem instance = Instantiate(impactEffect, t.position, Quaternion.identity);
            // instance.gameObject.transform.parent = transform;
        }
    }
}
