using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;

    public GameState currentState;
    public event Action<GameState> OnGameStateChange;   //Used to alert other scripts when game state changes
    private int enemyCount;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateGameState(GameState.Game);
    }

    private void Update()
    {
        enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;

        if (enemyCount <= 0)
        {
            UpdateGameState(GameState.Win);
        }
    }

    public void UpdateGameState(GameState state)
    {
        currentState = state;

        switch (state) 
        {
            case (GameState.Game):
                break;
            case (GameState.Win):
                break;
            case (GameState.Lose):
                break;
            default:
                break;
        }

        OnGameStateChange?.Invoke(state);   //Alerts any script that is "listening" that the game state has changed
    }
    
}
public enum GameState
{
    Win,
    Game,
    Lose
}
