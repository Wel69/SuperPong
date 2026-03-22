using UnityEngine;

public class Ball : MonoBehaviour
{
    public float startSpeed = 7f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Debug.Log("Ball Awake: rb = " + rb);
    }

    void Start()
    {
        Launch();
    }

    public void Launch()
    {
        Debug.Log("Ball Launch called");
        transform.position = Vector3.zero;
        rb.linearVelocity = Vector2.zero;

        float x = Random.value > 0.5f ? 1f : -1f;
        float y = Random.Range(-0.75f, 0.75f);

        Vector2 dir = new Vector2(x, y).normalized;
        rb.AddForce(dir * startSpeed, ForceMode2D.Impulse);
        Debug.Log("Ball launched with dir: " + dir + ", speed: " + startSpeed);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Ball collided with: " + collision.gameObject.name);

        Vector2 vel = rb.linearVelocity;
        float speed = vel.magnitude;

        if (collision.gameObject.CompareTag("Paddle") || collision.gameObject.name.Contains("Player"))
        {
            // Bounce X via paddle
            if (speed < 0.1f)
            {
                vel = new Vector2((transform.position.x < collision.transform.position.x ? -1f : 1f), Random.Range(-0.3f, 0.3f));
                speed = startSpeed;
            }
            else
            {
                vel.x = -vel.x;
            }

            rb.linearVelocity = vel.normalized * Mathf.Max(speed, startSpeed * 0.8f);
            Debug.Log("Ball bounced off paddle, new velocity: " + rb.linearVelocity);
        }
        else if (collision.gameObject.name.Contains("Wall") || collision.gameObject.CompareTag("Wall"))
        {
            // Bounce Y via wall
            if (speed < 0.1f)
            {
                vel = new Vector2(Random.Range(-0.3f, 0.3f), (transform.position.y < collision.transform.position.y ? -1f : 1f));
                speed = startSpeed;
            }
            else
            {
                vel.y = -vel.y;                // Ensure minimum angle to prevent horizontal bouncing
                if (Mathf.Abs(vel.y) < 0.2f)
                {
                    vel.y = Mathf.Sign(vel.y) * 0.2f + Random.Range(-0.1f, 0.1f);
                }            }

            rb.linearVelocity = vel.normalized * Mathf.Max(speed, startSpeed * 0.8f);
            Debug.Log("Ball bounced off wall, new velocity: " + rb.linearVelocity);
        }
    }
}