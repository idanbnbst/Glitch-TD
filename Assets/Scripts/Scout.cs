using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scout : MonoBehaviour
{
    Spawner myLaneSpawner;
    void Start()
    {
        SetLaneSpawner();
    }

    void Update()
    {
        if (IsEnemyInLane())
            GetComponent<Animator>().SetBool("isDefending", true);
        else
            GetComponent<Animator>().SetBool("isDefending", false);
    }

    void SetLaneSpawner()
    {
        Spawner[] spawners = FindObjectsByType<Spawner>(FindObjectsSortMode.None);

        foreach (Spawner spawner in spawners)
        {
            bool roughlySameAxis =
            Mathf.Abs(spawner.transform.position.y - transform.position.y) <= Mathf.Epsilon;

            if (roughlySameAxis)
                myLaneSpawner = spawner;
        }
    }

    bool IsEnemyInLane()
    {
        if (!myLaneSpawner)
            return false;

        bool isEnemy = transform.IsChildOf(myLaneSpawner.transform);
        if (!isEnemy)
            return myLaneSpawner.transform.childCount > 0;

        return false;
    }
}
