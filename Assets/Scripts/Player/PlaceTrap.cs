using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlaceTrap : MonoBehaviour
{
    //TODO: Access some of these variables without using the inspector
    //NOTE: Use scriptable objects for traps if each trap requires holding more information than just build times?

    [SerializeField] Transform placePoint;
    [SerializeField] GameObject[] traps = new GameObject[3];
    public int currentTrapIndex;

    [SerializeField] LayerMask walls;
    [SerializeField] LayerMask trapsLayer;

    PlayerMovement pm;

    //Player input
    bool placeInput;
    bool changeTrapInput;

    //Build time
    [SerializeField] Image buildMeter;
    [SerializeField] float[] buildTimes = new float[3];
    float buildTimer;

    //Make these static because multiple scripts have to access them.
    public static bool building;
    public static Vector2 buildingOnCell;

    private void Start()
    {
        //Subscribe to Events
        GameManager.Instance.OnGameStateChange += DisableInput;

        pm = GetComponent<PlayerMovement>();
        currentTrapIndex = 0;
    }

    private void OnDestroy()
    {
        GameManager.Instance.OnGameStateChange -= DisableInput;
    }

    private void Update()
    {
        placeInput = Input.GetKey(KeyCode.Space);
        changeTrapInput = Input.GetKeyDown(KeyCode.LeftShift);

        if (!pm.isMoving)
        {
            if (placeInput)
            {
                if (!Physics2D.OverlapCircle(placePoint.position, 0.2f, walls) && !Physics2D.OverlapCircle(placePoint.position, 0.2f, trapsLayer))
                {
                    if (buildTimer < 0)
                    {
                        buildTimer = 0;
                    } else if (buildTimer >= 0)
                    {
                        buildTimer += Time.deltaTime;
                    }

                    if (buildTimer >= buildTimes[currentTrapIndex])
                    {
                        Instantiate(traps[currentTrapIndex], placePoint.position, Quaternion.identity);
                        buildTimer = 0;
                    }
                }                   
            }           
        }

        if (changeTrapInput)
        {
            if (currentTrapIndex < traps.Length - 1)
            {
                currentTrapIndex++;
            }
            else
            {
                currentTrapIndex = 0;
            }            
        }

        //Reset build meter if space is not held
        if (!placeInput)
        {
            buildTimer = 0;
        }

        //Build meter UI
        if (buildTimer > 0)
        {
            ShowBuildMeter();

            if (!building)
            {
                LevelSetup.grid.GetCoords(placePoint.position, out int x, out int y);
                buildingOnCell = new Vector2(x, y);

                building = true;
            }
                
        } else
        {
            buildMeter.enabled = false;
            building = false;
        }
    }

    //Move this to a different script like a "PlayerController"?
    private void DisableInput(GameState state)
    {
        if (state == GameState.Lose || state == GameState.Win)
        {
            this.enabled = false;
            pm.enabled = false;
        }       
    }

    private void ShowBuildMeter()
    {
        buildMeter.rectTransform.position = placePoint.position;
        buildMeter.enabled = true;
        buildMeter.fillAmount = buildTimer / buildTimes[currentTrapIndex];
    }
}
