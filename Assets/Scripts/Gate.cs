using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gate : MonoBehaviour
{

    private void Start()
    {
        GameManager.Instance.OnGameStateChange += DestroyGate;
    }

    private void OnDestroy()
    {
        GameManager.Instance.OnGameStateChange -= DestroyGate;
    }

    void DestroyGate(GameState state)
    {
        if (state == GameState.Win)
            gameObject.SetActive(false);
    }
}
