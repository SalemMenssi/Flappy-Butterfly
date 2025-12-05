using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Butterfly : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D MyRigidbody2D; 
    [SerializeField]
    private float flapStrength=4.5f;

    private bool isAlive = true;
    private Animator animator;
    private GameManager gameManager;


    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        gameManager = GameObject.FindWithTag("Manager").GetComponent<GameManager>();
    }

    void Update()
    {
        if (Input.anyKeyDown && isAlive)
        {
            MyRigidbody2D.velocity = Vector2.up * flapStrength;
            animator.SetTrigger("Fly");
        }

        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        gameManager.GameOver();
        isAlive = false;
    }
}
