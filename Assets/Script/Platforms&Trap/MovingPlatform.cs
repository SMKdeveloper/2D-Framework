using System;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;

public class MovingPlatform : MonoBehaviour
{
    //need to find a solution in case player go out of platform 
    public Transform posA, posB;

    public float speed;

    private Vector3 nextPosition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextPosition = posB.position;

    }

    // Update is called once per frame
    void Update()
    {
        //moving logic
        transform.position = Vector3.MoveTowards(transform.position, nextPosition, speed * Time.deltaTime);
        if (transform.position == nextPosition)
        {
            nextPosition = (nextPosition == posA.position) ? posB.position : posA.position;
        }
    }
 
    //To avoid player sliding, when the player is on the platform he'll become a child of the platform
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.gameObject.transform.parent = transform;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.gameObject.transform.parent = null;
        }
    }
}
