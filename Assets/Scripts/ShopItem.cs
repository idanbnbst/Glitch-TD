using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopItem : MonoBehaviour
{
    [SerializeField] GameObject itemPrefab;
    [SerializeField] int cost;
    Placement placement;
    void Start()
    {
        placement = FindAnyObjectByType<Placement>();
    }

    public void Pick()
    {
        if (!itemPrefab)
            return;

        placement.SetSelectedItemPrefab(itemPrefab);
        placement.SetSelectedItemPrice(cost);

        if (FindAnyObjectByType<Resources>().Coins < cost)
            FindAnyObjectByType<CoinsDisplay>().SetLackColor();
        else
            FindAnyObjectByType<CoinsDisplay>().SetEnoughColor();
    }

    public int GetItemPrice()
    {
        return cost;
    }
}
