using System;
using UnityEngine;

public class Boss : MonoBehaviour {
    [SerializeField] float bossSpeed = 0.5f;
    [SerializeField] AudioClip enemyExplosion;
    [SerializeField] GameObject explosion;
    private Boolean enemiesCleaned = false;

    private Vector3 movementVector = new Vector3(1, 0, 0);
    Vector3 targetPosition;
    System.Boolean movementDone = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        targetPosition = transform.position + new Vector3(0, -5, 0);

    }

    // Update is called once per frame
    void Update() {
        if (!GameState.Instance.bossHidden && !enemiesCleaned) {
            GameObject[] enemigos = GameObject.FindGameObjectsWithTag("EnemyShip");

            foreach (GameObject enemigo in enemigos) {
                AudioSource.PlayClipAtPoint(enemyExplosion, transform.position);
                Instantiate(explosion, enemigo.transform.position, Quaternion.identity);
                Destroy(enemigo);
            }
            enemiesCleaned = true;
        }
        if (!GameState.Instance.bossHidden && !movementDone) {
            executeStartupMovement();
        }
        if (!GameState.Instance.bossHidden && movementDone) {
            executeMovement();
        }
    }

    private void executeStartupMovement() {

        transform.position = transform.position + Vector3.down * bossSpeed * Time.deltaTime;
        if (transform.position.y < targetPosition.y) {
            movementDone = true;
        }
    }

    private void executeMovement() {
        transform.position = transform.position + movementVector * bossSpeed * Time.deltaTime;
        if (Math.Abs(transform.position.x) > (targetPosition.x + 6f)) {
            movementVector = movementVector * -1f;
        }

    }


    private void OnTriggerEnter2D(Collider2D collision) {


        if (collision.CompareTag("PlayerBullet")) {
            if (!GameState.Instance.bossHidden) {
                GameState.Instance.currentBossHPNumber--;
                AudioSource.PlayClipAtPoint(enemyExplosion, transform.position);
                Instantiate(explosion, collision.transform.position, Quaternion.identity);
                Destroy(collision.gameObject);

                if (GameState.Instance.currentBossHPNumber < 1) {
                    GameState.Instance.bossKilled = true;
                    GameState.Instance.enemyKilled();
                }

            }
        }

    }

}
