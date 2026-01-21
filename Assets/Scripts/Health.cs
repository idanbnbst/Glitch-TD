using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int health = 100;
    [SerializeField] int killPoints;
    [Header("Blink Settings")]
    [SerializeField] bool blinkable;
    [SerializeField] Color32 blinkColor;
    [SerializeField] int blinks = 3;
    [SerializeField] float blinkInterval = 0.1f;

    public int GetHealth()
    {
        return health;
    }
    public bool HasMutualParent(GameObject other)
    {
        if (!gameObject.transform.parent || !other.transform.parent)
            return false;
        return gameObject.transform.parent.Equals(other.transform.parent);
    }

    public bool IsFriendlyFire(GameObject other)
    {
        if (other.transform.IsChildOf(transform) ||
                (transform.IsChildOf(GameObject.Find("Player").transform) &&
                other.transform.IsChildOf(GameObject.Find("Player").transform))
            )
            return true;
        return false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        GameObject otherObject = other.gameObject;

        if (HasMutualParent(otherObject) ||
            IsFriendlyFire(otherObject) ||
            other.tag == "GameController")
            return;
    }

    public void TakeDamage(int damage)
    {
        if (blinkable)
            StartCoroutine(Blink());

        health -= damage;
        GetComponentInChildren<HealthSliderController>().UpdateSliderValue(damage);
        if (health <= 0)
        {
            float delayTime = blinkInterval * blinks;
            Destroy(gameObject, delayTime);
            FindAnyObjectByType<Resources>().Coins += killPoints;
        }
    }

    IEnumerator Blink()
    {
        SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        for (int i = 1; i <= blinks; i++)
        {
            spriteRenderer.color = blinkColor;
            yield return new WaitForSeconds(blinkInterval);
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(blinkInterval);
        }
    }

}