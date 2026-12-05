using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour {

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float speed = -10;
    [SerializeField] GameObject shotType;
    [SerializeField] private float fireRate = 0.1f;
    [SerializeField] AudioClip shotSound;
    [SerializeField] AudioClip enemyExplosion;
    [SerializeField] GameObject explosion;
    Vector3 targetPosition;

    Boolean isShooting = false;
    Boolean targetPositionReached = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        targetPosition = transform.position + new Vector3(0, -5, 0);

    }

    // Update is called once per frame
    void Update() {

        if (targetPosition.y < transform.position.y) {
            transform.position = transform.position + Vector3.up * speed * Time.deltaTime;
        }
        else {
            targetPositionReached = true;
        }
        if (targetPositionReached && !isShooting) {
            StartCoroutine(startShooting());
            isShooting = true;
        }
    }

    private bool isOutsideCamera(Vector3 position) {
        Vector3 viewPosition = Camera.main.WorldToViewportPoint(position);
        return viewPosition.x < 0 || viewPosition.x > 1 || viewPosition.y < 0 || viewPosition.y > 1;
    }

    private void OnTriggerEnter2D(UnityEngine.Collider2D collision) {

        if (!isOutsideCamera(transform.position)) {
            if (collision.CompareTag("PlayerBullet")) {
                AudioSource.PlayClipAtPoint(enemyExplosion, transform.position);
                Instantiate(explosion, transform.position, Quaternion.identity);
                Destroy(collision.gameObject);
                Destroy(gameObject);
                GameState.Instance.enemyKilled();
            }

        }
    }

    private IEnumerator startShooting() {
        //Random delay so that not all shots start at the same time
        float randomWait = UnityEngine.Random.Range(0f, 0.5f);
        yield return new WaitForSeconds(randomWait);

        while (true) {

            if (shotType != null) {
                AudioSource.PlayClipAtPoint(shotSound, transform.position);
                Instantiate(shotType, transform.position, Quaternion.identity);
            }
            yield return new WaitForSeconds(fireRate);

        }
    }
}
