using System;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    //need to find a solution in case player go out of platform 
    public Transform posA, posB;

    public float speed;

    private Vector3 targetPos;
    
    [Header("Player Check")]
    PlayerController playerController;
    Rigidbody2D rb; //rigidbody of the platform
    private Vector3 moveDirection;

    private void Awake()
    {
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetPos = posB.position;
        DirectionCalculate();
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position, posA.position) < 0.05f)
        {
            targetPos = posB.position;
            DirectionCalculate();
        }

        if (Vector2.Distance(transform.position, posB.position) < 0.05f )
        {
            targetPos = posA.position;
            DirectionCalculate();
        }
    }

    private void FixedUpdate()
    {
        if (playerController.isOnPlatform)
        {
            rb.linearVelocity = moveDirection * speed;
        }
        
    }

    void DirectionCalculate()
    {
            moveDirection = (targetPos - transform.position).normalized;
    }
    //To avoid player sliding, when the player is on the platform he'll become a child of the platform
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerController.isOnPlatform = true;
            playerController.platformRb = rb;
            Debug.Log("OnPlatform");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerController.isOnPlatform = false;
        }
    }
}
