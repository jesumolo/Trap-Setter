using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] GameObject winMenu;
    [SerializeField] GameObject loseMenu;

    private void Awake()
    {

    }

    private void OnDestroy()
    {
        //GameManager.Instance.OnGameStateChange -= OnPlayerWin;
        GameManager.Instance.OnGameStateChange -= OnPlayerLose;
    }

    private void Start()
    {
        //GameManager.Instance.OnGameStateChange += OnPlayerWin;
        GameManager.Instance.OnGameStateChange += OnPlayerLose;

        winMenu.SetActive(false);
        loseMenu.SetActive(false);
    }

    /*void OnPlayerWin(GameState state)
    {
        if (state == GameState.Win)
        {
            winMenu.SetActive(true);
        }        
    }*/

    void OnPlayerLose(GameState state) 
    {
        if (state == GameState.Lose) 
        {
            loseMenu.SetActive(true);
        }       
    }
}
