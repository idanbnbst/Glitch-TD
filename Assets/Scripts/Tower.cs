using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    void OnDestroy()
    {
        // Tower has not been destroyed by damage
        if (GetComponent<Health>().GetHealth() > 0)
            return;

        FindAnyObjectByType<GameManager>().GameOver();
    }
}
