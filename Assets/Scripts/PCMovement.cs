using Unity.Mathematics;
using UnityEngine;

public class PCMovement : MonoBehaviour
{
    public GameObject ball;
    public float speed;
    public float deadzone;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float distanceY = ball.transform.position.y - transform.position.y;
        float velocidadeDesejada = distanceY * 10f; 
        rb.linearVelocityY = Mathf.Clamp(velocidadeDesejada, -speed, speed);
    }
}
