using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    [Tooltip("Load time between scenes in seconds")]
    [SerializeField] float loadTime = 3f;
    [Tooltip("Load time on game over in seconds")]
    [SerializeField] float gameOverTime = 1f;
    int currentSceneIndex;
    void Start()
    {
        currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex == 0)
            Invoke("LoadMainMenu", loadTime);
    }
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }

    public void LoadSetting()
    {
        SceneManager.LoadScene("Settings");
    }

    public void Play()
    {
        SceneManager.LoadScene("Game");
    }

    public void GameOver()
    {
        Debug.Log("Game Over");
        FindAnyObjectByType<Timer>().Stop();
        TerminateSpawners();
        Invoke("LoadMainMenu", gameOverTime);
    }

    void TerminateSpawners()
    {
        Spawner[] spawners = FindObjectsByType<Spawner>(FindObjectsSortMode.None);
        foreach (Spawner spawner in spawners)
            spawner.Kill();
    }

    public void Quit()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}