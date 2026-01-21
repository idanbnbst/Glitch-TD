using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Placement : MonoBehaviour
{
    GameObject prefab;
    int itemPrice;
    Resources playerResources;
    void Start()
    {
        playerResources = FindAnyObjectByType<Resources>();
    }
    public bool HasItemSelected()
    {
        return prefab ? true : false;
    }
    public void SetSelectedItemPrefab(GameObject newPrefab)
    {
        prefab = newPrefab;
    }
    public void SetSelectedItemPrice(int newPrice)
    {
        itemPrice = newPrice;
    }
    void OnMouseDown() // Detects a mouse click within the core game zone
    {
        TryToPlaceItem();
    }

    void TryToPlaceItem()
    {
        if (!prefab)
            return;
        else if (!playerResources.HaveEnoughCoins(itemPrice))
        {
            Debug.Log("You don't have enough coins for this item.");
            return;
        }

        FindAnyObjectByType<DeadZone>().SetZoneState(false);
        BuyItem();
        prefab = null;
    }

    void BuyItem()
    {
        PlaceItem(GetMouseClickPosition());
        playerResources.Coins -= itemPrice;
        FindAnyObjectByType<CoinsDisplay>().UpdateLabel();
    }

    void PlaceItem(Vector2 worldPos)
    {
        GameObject item = Instantiate(prefab, worldPos, Quaternion.identity) as GameObject;
        item.transform.parent = playerResources.transform;
    }

    Vector2 GetMouseClickPosition()
    {
        Vector2 clickPos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(clickPos);
        worldPos = CenterInSlot(worldPos);
        return worldPos;
    }

    Vector2 CenterInSlot(Vector2 position)
    {
        int centerX = Mathf.RoundToInt(position.x);
        int centerY = Mathf.RoundToInt(position.y);
        return new Vector2(centerX, centerY);
    }
}
