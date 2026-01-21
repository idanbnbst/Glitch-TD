using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ranger : MonoBehaviour
{
    GameObject target;
    void Update()
    {
        if (!target)
            GetComponent<Animator>().SetBool("isAttacking", false);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        LockTarget(other.gameObject);
    }
    // void OnTriggerEnter2D(Collider2D other)
    // {
    //     LockTarget(other.gameObject);
    // }

    void LockTarget(GameObject target)
    {
        Health targetHealth = target.GetComponent<Health>();
        if (!targetHealth ||
            targetHealth.HasMutualParent(gameObject) || targetHealth.IsFriendlyFire(gameObject))
            return;

        this.target = target;
        GetComponent<Animator>().SetBool("isAttacking", true);
    }

    public void AttackTarget()
    {
        if (!target)
            return;

        target.GetComponent<Health>().TakeDamage(GetComponent<DamageDealer>().Damage);
    }
}

