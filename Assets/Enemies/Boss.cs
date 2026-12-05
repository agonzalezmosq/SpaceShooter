using UnityEngine;

public class Boss : MonoBehaviour {
    [SerializeField] float bossSpeed = 0.5f;
    [SerializeField] AudioClip enemyExplosion;
    [SerializeField] GameObject explosion;


    Vector3 targetPosition;
    System.Boolean movementDone = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        targetPosition = transform.position + new Vector3(0, -5, 0);

    }

    // Update is called once per frame
    void Update() {
        if (!GameState.Instance.bossHidden && !movementDone) {
            executeMovement();
        }
    }

    private void executeMovement() {

        GameObject[] enemigos = GameObject.FindGameObjectsWithTag("EnemyShip");

        foreach (GameObject enemigo in enemigos) {
            AudioSource.PlayClipAtPoint(enemyExplosion, transform.position);
            Instantiate(explosion, enemigo.transform.position, Quaternion.identity);
            Destroy(enemigo);
        }


        transform.position = transform.position + Vector3.down * bossSpeed * Time.deltaTime;
        if (transform.position.y < targetPosition.y) {
            movementDone = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("PlayerBullet")) {
            GameState.Instance.currentBossHPNumber--;
            AudioSource.PlayClipAtPoint(enemyExplosion, transform.position);
            Instantiate(explosion, transform.position, Quaternion.identity);
            Destroy(collision.gameObject);

            if (GameState.Instance.currentBossHPNumber < 1) {
                GameState.Instance.bossKilled = true;
                GameState.Instance.enemyKilled();
            }

        }

    }

}
