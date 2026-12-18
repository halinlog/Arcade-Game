using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    Rigidbody2D rigidbody2D;
    const float moveSpeed = 12;

    GameManager gameManager;

    int scoreValue = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();

        gameManager = GameManager.instance;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnemyMove(Vector2 direction, float distance)
    {
        rigidbody2D.linearVelocity = moveSpeed * direction;

        StartCoroutine(WaitToStopMove(distance));
    }

    IEnumerator WaitToStopMove(float wait)
    {
        yield return new WaitForSeconds(wait);

        rigidbody2D.linearVelocity = Vector2.zero;
    }

    private void Shoot()
    {
        GameObject laserObj = gameManager.poolManager.RequestLaserObject(PoolManager.ObjectType.EnemyLaser);
        laserObj.transform.SetPositionAndRotation(transform.position, Quaternion.identity);
    }

    public void RequestShoot()
    {
        float randomTime = Random.Range(0, 0.5f);
        StartCoroutine(WaitToShoot(randomTime));
    }

    IEnumerator WaitToShoot(float wait)
    {
        yield return new WaitForSeconds(wait);
        Shoot();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("PlayerLaser"))
        {
            gameManager.AddScore(scoreValue);
            gameObject.SetActive(false);
            StartDestroyEffect();
        }
    }

    private void StartDestroyEffect()
    {
        GameObject destroyEffect = gameManager.poolManager.RequestLaserObject(PoolManager.ObjectType.DestroyEffect);

        destroyEffect.transform.SetPositionAndRotation(transform.position, Quaternion.identity);
    }
}
