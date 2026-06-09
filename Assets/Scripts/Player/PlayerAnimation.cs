using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] Sprite[] playerSprites = new Sprite[4];
    Animator anim;
    SpriteRenderer sr;
    PlayerMovement pm;
    Direction dirFacing;
    int dirFacingValue;

    private void Start()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        pm = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        /*dirFacing = pm.currentDir;
        Debug.Log(dirFacingValue);

        if (pm.isMoving)
        {
            anim.enabled = true;
            anim.SetBool("isMoving", true);
            anim.SetInteger("dirFacingValue", dirFacingValue);
        }
        else
            anim.enabled = false;

        switch (dirFacing)
        {
            case Direction.Down:
                sr.sprite = playerSprites[0];   
                dirFacingValue = 0;             //0 = down
                break;
            case Direction.Up:
                sr.sprite = playerSprites[1];  
                dirFacingValue = 1;             //1 = up
                break;
            case Direction.Left:
                sr.sprite = playerSprites[2];
                dirFacingValue = 2;             //2 = left
                break;
            case Direction.Right:
                sr.sprite = playerSprites[3];
                dirFacingValue = 3;             //3 = right
                break;
        }*/
    }
}
