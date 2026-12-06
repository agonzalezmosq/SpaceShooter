using System;
using System.Collections;
using UnityEngine;

public class Boss : MonoBehaviour {
    [Header("Shots")]
    [SerializeField] GameObject shotLeftCannon;
    [SerializeField] GameObject shotLeftCenterCannon;
    [SerializeField] GameObject shotRightCenterCannon;
    [SerializeField] GameObject shotRightCannon;
    [SerializeField] AudioClip shotSound;

    [Header("Cannon Position")]
    [SerializeField] Transform LC;
    [SerializeField] Transform CLC;
    [SerializeField] Transform CRC;
    [SerializeField] Transform RC;


    [Header("Other")]
    [SerializeField] float bossSpeed = 0.5f;
    [SerializeField] AudioClip enemyExplosion;
    [SerializeField] GameObject explosion;
    [SerializeField] AudioClip winSound;
    [SerializeField] AudioSource BGMusic;
    private Boolean enemiesCleaned = false;
    private Boolean isShooting = false;
    private Vector3 movementVector;
    Vector3 targetPosition;
    System.Boolean movementDone = false;
    [SerializeField] private float fireRate = 0.1f;

    //Death sequence
    private Boolean isDying = false;
    private Boolean startedDying = false;
    private float deathTimer = 4f;
    private Vector3 deathPosition;
    Vector3 deathMovement = new Vector3(1, 0, 0);
    Vector3 upMov = new Vector3(0, 1, 0);
    BoxCollider2D bossBoxCollider;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        targetPosition = transform.position + new Vector3(0, -5, 0);
        movementVector = new Vector3(1, 0, 0);
        bossBoxCollider = GetComponent<BoxCollider2D>();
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
        if (!GameState.Instance.bossHidden && movementDone && !isDying) {
            executeMovement();
            if (!isShooting) {
                isShooting = true;
                StartCoroutine(bossStartShooting());
            }
        }



        if (isDying && !startedDying) {
            isShooting = false;
            StopAllCoroutines();
            BGMusic.Stop();
            AudioSource.PlayClipAtPoint(winSound, transform.position);
            StartCoroutine(deathSequence());
            StartCoroutine(deathExplosions());

        }

        if (isDying && startedDying) {

            transform.position = transform.position + deathMovement * 10f * Time.deltaTime;
            transform.position = transform.position + upMov * 5f * Time.deltaTime;
            if (Math.Abs(transform.position.x - deathPosition.x) > 0.5f) {
                deathMovement = deathMovement * -1;
            }

            if (Math.Abs(transform.position.y - deathPosition.y) > 0.5f) {
                upMov = upMov * -1;
            }
        }
    }

    private IEnumerator deathExplosions() {

        while (true) {
            float ExplosionXCoord = UnityEngine.Random.Range(bossBoxCollider.bounds.min.x, bossBoxCollider.bounds.max.x);
            float ExplosionYCoord = UnityEngine.Random.Range(bossBoxCollider.bounds.min.y, bossBoxCollider.bounds.max.y);
            AudioSource.PlayClipAtPoint(enemyExplosion, new Vector3(ExplosionXCoord, ExplosionYCoord, 0));
            Instantiate(explosion, new Vector3(ExplosionXCoord, ExplosionYCoord, 0), Quaternion.identity);
            yield return new WaitForSeconds(0.3f);
        }
    }


    private IEnumerator deathSequence() {
        startedDying = true;
        //cambiar musica
        yield return new WaitForSeconds(deathTimer);
        GameState.Instance.enemyKilled();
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

    private IEnumerator bossStartShooting() {
        while (true) {

            //Left Cannon
            if (shotLeftCannon != null) {
                AudioSource.PlayClipAtPoint(shotSound, transform.position);
                Instantiate(shotLeftCannon, LC.transform.position, Quaternion.identity);
            }



            //Center Left Cannon
            if (shotLeftCenterCannon != null) {
                AudioSource.PlayClipAtPoint(shotSound, transform.position);
                Instantiate(shotLeftCenterCannon, CLC.transform.position, Quaternion.identity);
            }



            //Center Right Cannon
            if (shotRightCenterCannon != null) {
                AudioSource.PlayClipAtPoint(shotSound, transform.position);
                Instantiate(shotRightCenterCannon, CRC.transform.position, Quaternion.identity);
            }


            //Left Cannon
            if (shotRightCannon != null) {
                AudioSource.PlayClipAtPoint(shotSound, transform.position);
                Instantiate(shotRightCannon, RC.transform.position, Quaternion.identity);
            }
            yield return new WaitForSeconds(fireRate);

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

                    // que rocas y balas no nos maten
                    GameObject[] bullets = GameObject.FindGameObjectsWithTag("EnemyBullet");

                    foreach (GameObject bullet in bullets) {
                        bullet.GetComponent<CircleCollider2D>().enabled = false;
                    }



                    isDying = true;
                    deathPosition = transform.position;

                }

            }
        }

    }

}
