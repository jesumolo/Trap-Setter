using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] Image gameEndPanel;
    [SerializeField] TextMeshProUGUI winText;
    [SerializeField] TextMeshProUGUI loseText;

    private void Awake()
    {

    }

    private void OnDestroy()
    {
        GameManager.Instance.OnGameStateChange -= OnPlayerWin;
        GameManager.Instance.OnGameStateChange -= OnPlayerLose;
    }

    private void Start()
    {
        GameManager.Instance.OnGameStateChange += OnPlayerWin;
        GameManager.Instance.OnGameStateChange += OnPlayerLose;

        gameEndPanel.enabled = false;
        winText.enabled = false;
        loseText.enabled = false;
    }

    void OnPlayerWin(GameState state)
    {
        if (state == GameState.Win)
        {
            gameEndPanel.enabled = true;
            winText.enabled = true;
        }        
    }

    void OnPlayerLose(GameState state) 
    {
        if (state == GameState.Lose) 
        {
            gameEndPanel.enabled = true;
            loseText.enabled = true;
        }       
    }
}
