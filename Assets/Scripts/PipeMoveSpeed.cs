using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeMoveSpeed : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 5;
    [SerializeField]
    private float deadZone = -15;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += (Vector3.left * moveSpeed) * Time.deltaTime;

        if (transform.position.x < deadZone )
        {
            Destroy(gameObject);
        }
    }
}
