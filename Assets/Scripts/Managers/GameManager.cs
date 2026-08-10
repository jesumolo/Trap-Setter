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

    private GameObject[] teleportPoints;
    public List<Vector2> teleportPointCoords = new();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateGameState(GameState.Game);

        teleportPoints = GameObject.FindGameObjectsWithTag("TeleportPoint");
        foreach (GameObject obj in  teleportPoints)
        {
            LevelSetup.grid.GetCoords(obj.transform.GetChild(0).transform.position, out int x, out int y);
            teleportPointCoords.Add(new Vector2(x, y));
        }        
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
