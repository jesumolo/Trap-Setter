using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Windows;

public class TrapHole : MonoBehaviour
{
    int TRAPVALUE = 1;
    int posCoordsX, posCoordsY;
    Vector2Int posCoords;

    BoxCollider2D collider;

    private void Start()
    {
        //LevelSetup.grid.SetValue(transform.position, TRAPVALUE);
        collider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        Collider2D victim = Physics2D.OverlapBox(transform.position, new Vector2(1f, 1f), 0f);
        
        if (victim != null)
        {
            if (victim.gameObject.tag == "MovePoint")
            {
                GameObject obj = victim.GetComponent<MovePointStoreParent>().originalParent.gameObject;

                if (obj != null)
                {
                    if (obj.tag == "Enemy")
                    {
                        Destroy(obj);
                        Destroy(victim.gameObject);
                    } else if (obj.tag == "Player")
                    {
                        GameManager.Instance.UpdateGameState(GameState.Lose);
                    }
                    
                }

            }  
        }
        
    }
}
