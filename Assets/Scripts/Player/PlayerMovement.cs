using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //Declare player objects in static fields so other scripts can access them
    public static GameObject player;
    public static GameObject playerMovePoint;

    //Player input
    Vector2 input;

    //Animation
    Animator anim;

    //Basic movement
    [SerializeField] float speed;
    [SerializeField] Transform movePoint;

    //Facing direction controller
    [SerializeField] Transform placePoint;
    Direction oldDir;
    public Direction currentDir;
    [SerializeField] float moveDelay;
    float moveDelayTimer = 0f;

    public bool isMoving;

    //Collision
    [SerializeField] LayerMask walls;

    private void Awake()
    {
        player = gameObject;
        playerMovePoint = movePoint.gameObject;
    }

    private void Start()
    {
        movePoint.parent = null;
        placePoint.localPosition = Vector3.down;
        currentDir = Direction.Down;

        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        //Store input
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        //Prevent diagonal movement
        if (input.x != 0)
            input.y = 0;

        //Player move towards move point
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, movePoint.position) <= 0.05f)
        {
            #region Direction facing manager

            oldDir = currentDir;

            if (input.y == -1)
                currentDir = Direction.Down;
            if (input.y == 1)
                currentDir = Direction.Up;
            if (input.x == -1)
                currentDir = Direction.Left;
            if (input.x == 1)
                currentDir = Direction.Right;

            switch (currentDir)
            {
                case (Direction.Down):
                    placePoint.localPosition = Vector2.down;
                    break;
                case (Direction.Up):
                    placePoint.localPosition = Vector2.up;
                    break;
                case (Direction.Left):
                    placePoint.localPosition = Vector2.left;
                    break;
                case (Direction.Right):
                    placePoint.localPosition = Vector2.right;
                    break;

            }

            if (currentDir != oldDir)
            {
                moveDelayTimer = moveDelay;
                //Alert other scripts that the player changed directions
                EventBus.Raise(EventType.PlayerChangeDir);
                LevelSetup.grid.GetCoords(player.transform.position, out int playerCoordsX, out int playerCoordsY);
                //Debug.Log("Player turned: (Pos: (" + playerCoordsX + ", " + playerCoordsY + "), Dir: " + PlayerMovement.player.GetComponent<PlayerMovement>().currentDir.ToString());
            }

            if (moveDelayTimer > 0f)
            {
                moveDelayTimer -= Time.deltaTime;
                return;
            }

            #endregion

            //Move "move point" according to input and collision
            if (Mathf.Abs(input.x) == 1)
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(input.x * 2, 0, 0), 0.2f, walls))
                    movePoint.position += new Vector3(input.x * 2, 0, 0);
            if (Mathf.Abs(input.y) == 1)
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, input.y * 2, 0), 0.2f, walls))
                    movePoint.position += new Vector3(0, input.y * 2, 0);

            isMoving = false;
        }
        else
            isMoving = true;

        Animate();

    }

    private void Animate()
    {
        anim.SetBool("isMoving", isMoving);
        anim.SetFloat("x", placePoint.localPosition.x);
        anim.SetFloat("y", placePoint.localPosition.y);
    }
}

public enum Direction
{
    Up,
    Down,
    Left,
    Right
}
