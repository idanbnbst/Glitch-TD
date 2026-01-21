using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    static AudioPlayer instance;
    AudioSource audioSource;
    void Awake()
    {
        ManageSingleton();
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = PlayerPrefsController.GetMasterVolume();
    }

    void ManageSingleton()
    {
        if (instance)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public float Volume
    {
        get { return audioSource.volume; }
        set { audioSource.volume = value; }
    }
}
