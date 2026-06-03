using System.Collections;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float startSpeed;
    public float maxSpeed;
    public float speedIncrease;
    public float currentSpeed;

    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(DelayedThrow());
    }
    public IEnumerator DelayedThrow()
    {
        currentSpeed = startSpeed;
        transform.position = Vector2.zero;
        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(2f);

        float dirX = Random.value < 0.5f ? -1f : 1f;
        float dirY = Random.Range(-0.8f, 0.8f);

        Vector2 dir = new Vector2(dirX, dirY);
        rb.linearVelocity = dir.normalized * currentSpeed;
    }

    void FixedUpdate()
    {
        if (rb.linearVelocity.magnitude < 0.1f)
        {
            return; 
        }

        Vector2 dir = rb.linearVelocity.normalized;

        if (Mathf.Abs(dir.y) < 0.05f) 
            dir.y = dir.y >= 0f ? 0.05f : -0.05f;

        if (Mathf.Abs(dir.x) < 0.05f)
            dir.x = dir.x >= 0f ? 0.05f : -0.05f;

        rb.linearVelocity = dir.normalized * currentSpeed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            currentSpeed += speedIncrease;
            if (currentSpeed >= maxSpeed) currentSpeed = maxSpeed;

            float offset = transform.position.y - collision.transform.position.y;
            float dirX = (transform.position.x > collision.transform.position.x) ? 1f : -1f;
            Vector2 novaDirecao = new Vector2(dirX, offset);

            rb.linearVelocity = novaDirecao.normalized * currentSpeed;
        }
    }
}
