using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExitPopup : MonoBehaviour
{
    [SerializeField] GameObject popupPanel;
    void Start()
    {
        popupPanel.SetActive(false);
    }

    public void Exit()
    {
        FindAnyObjectByType<GameManager>().LoadMainMenu();
    }

}
