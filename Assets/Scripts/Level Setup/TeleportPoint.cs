using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportPoint : MonoBehaviour
{
    GameObject[] movePoints;
    Transform bodyLandingPoint;
    Transform movePointLanding;
    
    private void Start()
    {
        bodyLandingPoint = transform.GetChild(0).GetComponent<Transform>();
        movePointLanding = transform.GetChild(1).GetComponent<Transform>();
        movePoints = GameObject.FindGameObjectsWithTag("MovePoint");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" || other.tag == "Enemy")
        {
            other.GetComponent<Transform>().position = bodyLandingPoint.position;

            movePoints = GameObject.FindGameObjectsWithTag("MovePoint");
            foreach (GameObject mp in movePoints)
            {
                if (mp.GetComponent<MovePointStoreParent>().originalParent != null)
                {
                    if (mp.GetComponent<MovePointStoreParent>().originalParent == other.transform)
                    {
                        mp.transform.position = movePointLanding.position;
                    }
                }                
            }

            if (other.tag == "Enemy")
            {
                if (other.gameObject.GetComponent<BasicEnemy>() != null)
                {
                    EventBus.Raise(EventType.EnemyUseTeleport);
                }
            }
        }
    }
}
