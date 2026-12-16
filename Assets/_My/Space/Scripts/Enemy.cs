using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    Rigidbody2D rigidbody2D;
    const float moveSpeed = 12;
    float moveTimer = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        moveTimer -= Time.deltaTime;
        if (moveTimer > 0)
            return;

        EnemyMove(Vector2.down);
    }

    private void EnemyMove(Vector2 direction)
    {
        moveTimer = 2;
        rigidbody2D.linearVelocity = moveSpeed * direction;

        StartCoroutine(WaitToStopMove(0.1f));
    }

    IEnumerator WaitToStopMove(float wait)
    {
        yield return new WaitForSeconds(wait);

        rigidbody2D.linearVelocity = Vector2.zero;
    }
}
