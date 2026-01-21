using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadZone : MonoBehaviour
{
    Placement placement;
    SpriteRenderer zone;

    void Start()
    {
        placement = FindAnyObjectByType<Placement>();
        zone = GetComponent<SpriteRenderer>();
        zone.enabled = false;
    }

    void OnMouseDown()
    {
        if (!placement.HasItemSelected())
            return;

        zone.enabled = true;
        placement.SetSelectedItemPrefab(null);
        Debug.Log("You cannot place items in this area.");
    }

    public void SetZoneState(bool state)
    {
        zone.enabled = state;
    }
}
