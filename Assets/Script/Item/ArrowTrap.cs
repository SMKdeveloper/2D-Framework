using UnityEngine;

public class ArrowTrap : MonoBehaviour
{
    Rigidbody2D rb;
    
    public float minSize = 0.5f;
    public float maxSize = 2.0f;
    
    public float minSpeed = 50f;
    public float maxSpeed = 150f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
       
        //randomize Size and Speed
        float randomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomSize, randomSize, 1);
        float randomSpeed = Random.Range(minSpeed, maxSpeed);
        
        rb.AddForce(Vector2.right * randomSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
