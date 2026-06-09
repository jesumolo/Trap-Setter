using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportPoint : MonoBehaviour
{
    //Transform playerMovePoint;
    GameObject[] movePoints;
    Transform bodyLandingPoint;
    Transform movePointLanding;
    
    private void Start()
    {
        bodyLandingPoint = transform.GetChild(0).GetComponent<Transform>();
        movePointLanding = transform.GetChild(1).GetComponent<Transform>();
        //playerMovePoint = PlayerMovement.playerMovePoint.transform;
        movePoints = GameObject.FindGameObjectsWithTag("MovePoint");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" || other.tag == "Enemy")
        {
            other.GetComponent<Transform>().position = bodyLandingPoint.position;

            foreach (GameObject mp in movePoints)
            {
                if (mp.GetComponent<MovePointStoreParent>().originalParent == other.transform)
                {
                    mp.transform.position = movePointLanding.position;
                }
            }

            if (other.tag == "Enemy")
            {
                if (other.gameObject.GetComponent<BasicEnemy>() != null)
                {
                    other.gameObject.GetComponent<BasicEnemy>().RequestRoamState();
                }
            }
        }
    }
}
