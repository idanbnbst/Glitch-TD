using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject[] prefabs;
    [SerializeField]
    float minSpawnTime = 5f, maxSpawnTime = 5f, cooldown = 1f;
    [SerializeField] bool loopSpawns = true;
    Coroutine spawnCoroutine;

    void Start()
    {
        spawnCoroutine = StartCoroutine(SpawnRepeating());
    }

    public void Kill()
    {
        StopCoroutine(spawnCoroutine);
    }

    IEnumerator SpawnRepeating()
    {
        yield return new WaitForSeconds(cooldown);
        do
        {
            int randomIndex = Random.Range(0, prefabs.Length);
            float delay = Random.Range(minSpawnTime, maxSpawnTime);
            Spawn(prefabs[randomIndex]);
            yield return new WaitForSeconds(delay);
        }
        while (loopSpawns);
    }

    void Spawn(GameObject obj)
    {
        GameObject instance = Instantiate(obj, transform.position, Quaternion.identity);
        instance.transform.parent = transform;
    }
}
