using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{
    [SerializeField]
    private GameObject Pipe;
    [SerializeField]
    private float spawnRate = 3;
    [SerializeField]
    private float hieghtOffset = 2.5f;

    private float timer = 0;

    void Start()
    {
        SpawnPipe();
    }

    void Update()
    {
        if (timer < spawnRate) 
        {
            timer += Time.deltaTime;
        }
        else 
        {
            SpawnPipe();
            timer = 0;
        }
    }

    public void SpawnPipe() 
    {
        float highestPoint = transform.position.y + hieghtOffset; 
        float lowestPoint = transform.position.y - hieghtOffset;

        Instantiate(Pipe,new Vector3(transform.position.x,Random.Range(lowestPoint,highestPoint),transform.position.z),transform.rotation);
    }
}
