using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Generator : MonoBehaviour
{
    [SerializeField] int minCoinsGeneration = 1, maxCoinsGeneration = 1;
    void GenerateCoins()
    {
        int generation = Random.Range(minCoinsGeneration, maxCoinsGeneration + 1);
        FindAnyObjectByType<Resources>().Coins += generation;
    }

    public int MinGeneration
    {
        get { return minCoinsGeneration; }
        set { minCoinsGeneration = value; }
    }

    public int MaxGeneration
    {
        get { return maxCoinsGeneration; }
        set { maxCoinsGeneration = value; }
    }
}
