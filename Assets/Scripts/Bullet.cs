using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField]private float lifetime = 1f;
    
    private void Awake()
    {
        Destroy(gameObject,lifetime);
    }
}
