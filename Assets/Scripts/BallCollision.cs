using UnityEngine;
using UnityEngine.UI;

public class BallCollision : MonoBehaviour
{
    private BallMovement ballMovement;

    void Start()
    {
        ballMovement = GetComponent<BallMovement>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Goal"))
        {
            if (transform.position.x < 0)
            {
                ScoreManager.Instance.AddScoreB();
            }
            else
            {
                ScoreManager.Instance.AddScoreA();
            }
            
            if (ballMovement && Time.timeScale != 0)
            {
                StartCoroutine(ballMovement.DelayedThrow());
            }
            else
            {
            }
        }
    }
}
