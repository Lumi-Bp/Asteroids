using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Round : MonoBehaviour
{
    private float minX = -9.2f;
    private float minY = -5.2f;
    private void FixedUpdate()
    {
        Vector3 pos = transform.position;

        if (pos.x < minX){pos.x = -minX;}
        else if (pos.x > -minX) { pos.x = minX; }

        if (pos.y < minY) { pos.y = -minY; }
        else if (pos.y > -minY) { pos.y = minY; }

        transform.position = pos;
    }
}