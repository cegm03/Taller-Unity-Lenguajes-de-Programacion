using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GarbageCollector : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(collision.gameObject);
    }
}
