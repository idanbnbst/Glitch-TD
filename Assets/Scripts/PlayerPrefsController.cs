using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPrefsController : MonoBehaviour
{
    const string MASTER_VOLUME_KEY = "master volume";
    const string DIFFICULTY_KEY = "difficulty";
    const float MIN_VOLUME = 0.0f;
    public const float DEFAULT_VOLUME = 0.5f;
    const float MAX_VOLUME = 1.0f;
    enum difficultyType { Rookie, Officer, Gereral };
    public const int DEFAULT_DIFFICULTY = (int)difficultyType.Officer;

    public static float GetMasterVolume()
    {
        return PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, DEFAULT_VOLUME);
    }
    public static void SetMasterVolume(float volume)
    {
        PlayerPrefs.SetFloat(MASTER_VOLUME_KEY, volume);
    }
    public static int GetDifficulty()
    {
        return PlayerPrefs.GetInt(DIFFICULTY_KEY, DEFAULT_DIFFICULTY);
    }
    public static void SetDifficulty(int level)
    {
        PlayerPrefs.SetInt(DIFFICULTY_KEY, level);
    }
}
