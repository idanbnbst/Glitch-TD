using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Resources : MonoBehaviour
{
    [SerializeField] int coins = 500;
    [SerializeField] int exp = 0;

    public int Coins
    {
        get { return coins; }
        set { coins = value; FindAnyObjectByType<CoinsDisplay>().UpdateLabel(); }
    }

    public int Exp
    {
        get { return exp; }
        set { exp = value; }
    }

    public bool HaveEnoughCoins(int cost)
    {
        return coins >= cost;
    }

    public bool ReachedTargetExp(int target)
    {
        return exp >= target;
    }
}
