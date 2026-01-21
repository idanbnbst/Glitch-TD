using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DataController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI data_name;
    [SerializeField] TextMeshProUGUI data_price;
    [SerializeField] Health health;
    [SerializeField] TextMeshProUGUI data_health;
    [SerializeField] DamageDealer damageDealer;
    [SerializeField] Generator generator;
    [SerializeField] TextMeshProUGUI data_additional;

    void Start()
    {
        InitPanelData();
    }

    void InitPanelData()
    {
        data_name.text = gameObject.name;
        data_price.text = "Price: " + GetComponent<ShopItem>().GetItemPrice();
        data_health.text = "Health: " + health.GetHealth();

        if (damageDealer)
            data_additional.text = "Damage: " + damageDealer.Damage;
        else if (generator)
            data_additional.text = "Gen. Rate: " + generator.MaxGeneration + "/sec";
    }
}
