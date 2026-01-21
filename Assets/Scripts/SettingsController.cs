using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsController : MonoBehaviour
{
    [SerializeField] Slider volumeSlider;
    [SerializeField] Slider difficultySlider;
    [SerializeField] TextMeshProUGUI volumePercentage;
    [SerializeField] Button defaultButton;
    void Start()
    {
        InitValues();
    }

    void InitValues()
    {
        SetVolumePercentge();
        volumeSlider.value = PlayerPrefsController.GetMasterVolume() * volumeSlider.maxValue;
        difficultySlider.value = PlayerPrefsController.GetDifficulty();
    }

    void SetVolumePercentge()
    {
        volumePercentage.text = DecimalRatio() * 100 + "%";
    }

    float DecimalRatio()
    {
        return volumeSlider.value / volumeSlider.maxValue;
    }

    public void UpdateVolume()
    {
        SetVolumePercentge();
        FindAnyObjectByType<AudioPlayer>().Volume = DecimalRatio();
    }

    public void ResetToDefault()
    {
        volumeSlider.value = PlayerPrefsController.DEFAULT_VOLUME * volumeSlider.maxValue;
        difficultySlider.value = PlayerPrefsController.DEFAULT_DIFFICULTY;
        DeselectButtons();
    }

    public void SaveAndExit()
    {
        PlayerPrefsController.SetMasterVolume(DecimalRatio());
        PlayerPrefsController.SetDifficulty((int)difficultySlider.value);
        FindAnyObjectByType<GameManager>().LoadMainMenu();
    }

    void DeselectButtons()
    {
        GameObject eventSystem = GameObject.Find("EventSystem");
        eventSystem.GetComponent<UnityEngine.EventSystems.EventSystem>().SetSelectedGameObject(null);
    }

}
