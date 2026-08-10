using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Windows;

public class TrapHole : MonoBehaviour
{
    int posCoordsX, posCoordsY;
    Vector2Int posCoords;

    SpriteRenderer sr;
    Color floorColor;
    float openToCloseTime = 2.5f;
    float otcTimer = 0;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        floorColor = sr.color;
    }

    private void Update()
    {
        Collider2D victim = Physics2D.OverlapBox(transform.position, new Vector2(1f, 1f), 0f);
        
        if (victim != null)
        {   
            if (victim.gameObject.tag == "MovePoint")
            {
                if (sr.color != Color.black)
                {
                    sr.color = Color.black;
                    otcTimer = openToCloseTime;
                }

                GameObject obj = victim.GetComponent<MovePointStoreParent>().originalParent.gameObject;

                if (obj != null)
                {
                    if (obj.tag == "Enemy")
                    {
                        Destroy(obj);
                        Destroy(victim.gameObject);
                    } 
                    else if (obj.tag == "Player")
                    {
                        GameManager.Instance.UpdateGameState(GameState.Lose);
                    }                    
                }
            }  
        }
        
        if (otcTimer > 0)
        {
            otcTimer -= Time.deltaTime;
        }
        else
        {
            sr.color = floorColor;
        }
    }
}
