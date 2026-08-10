using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePointStoreParent : MonoBehaviour
{
    public Transform originalParent;

    private void Awake()
    {
        originalParent = gameObject.transform.parent;
    }
}
