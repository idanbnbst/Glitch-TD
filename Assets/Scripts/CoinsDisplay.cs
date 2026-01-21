using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CoinsDisplay : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI coinsText;
    [SerializeField] Color standardTextColor;
    void Start()
    {
        UpdateLabel();
    }
    public void UpdateLabel()
    {
        coinsText.text = FindAnyObjectByType<Resources>().Coins.ToString();
    }
    public void SetLackColor()
    {
        coinsText.color = Color.red;
    }
    public void SetEnoughColor()
    {
        coinsText.color = standardTextColor;
    }
}
