using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthSliderController : MonoBehaviour
{
    Slider healthSlider;
    Canvas sliderCanvas;
    Health health;
    void Start()
    {
        sliderCanvas = GetComponent<Canvas>();
        healthSlider = GetComponent<Slider>();
        health = GetComponentInParent<Health>();
        InitSlider();
    }

    void InitSlider()
    {
        sliderCanvas.enabled = false;
        healthSlider.value = 0;
        healthSlider.maxValue = health.GetHealth();
    }

    public void UpdateSliderValue(int amount)
    {
        sliderCanvas.enabled = true;
        healthSlider.value += amount;
    }
}
