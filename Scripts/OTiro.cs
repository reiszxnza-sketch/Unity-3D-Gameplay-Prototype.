using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OTiro : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == 7)
        {
            Destroy(collision.gameObject);
        }
        Destroy(gameObject);
    }
}

