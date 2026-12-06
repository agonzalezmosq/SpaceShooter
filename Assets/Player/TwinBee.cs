using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour {
    [Header("Shot")]
    [SerializeField] GameObject ShotPreFab;
    [SerializeField] Transform shootPosition;
    [SerializeField] AudioClip shotSound;
    [SerializeField] AudioClip PlayerDamage;

    [Header("Characteristic")]
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] GameObject explosion;
    [SerializeField] GameObject pauseTexts;


    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shoot;
    [SerializeField] InputActionReference bomb;
    [SerializeField] InputActionReference pause;

    private Boolean mustShoot = false;

    Vector2 rawMovement;

    private void Awake() {

    }

    private void OnEnable() {
        move.action.Enable();
        shoot.action.Enable();
        bomb.action.Enable();
        pause.action.Enable();

        move.action.performed += OnMove;
        move.action.started += OnMove;
        move.action.canceled += OnMove;


        shoot.action.started += OnShoot;
        pause.action.started += OnPause;



    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

    }

    private bool isOutsideCamera(Vector3 position) {
        Vector3 viewPosition = Camera.main.WorldToViewportPoint(position);
        return viewPosition.x < 0 || viewPosition.x > 1 || viewPosition.y < 0 || viewPosition.y > 1;
    }


    // Update is called once per frame
    void Update() {
        if (mustShoot) {
            mustShoot = false;
            AudioSource.PlayClipAtPoint(shotSound, transform.position);
            Instantiate(ShotPreFab, shootPosition.position, Quaternion.identity);
        }
        Vector3 newPosition = transform.position + (Vector3)rawMovement * moveSpeed * Time.deltaTime;
        if (!isOutsideCamera(newPosition)) {
            transform.position = newPosition;
        }
    }

    private void OnDisable() {
        move.action.Disable();
        shoot.action.Disable();
        bomb.action.Disable();
        pause.action.Disable();

        move.action.performed -= OnMove;
        move.action.started -= OnMove;
        move.action.canceled -= OnMove;


        shoot.action.started -= OnShoot;
        pause.action.started -= OnPause;


    }


    private void OnMove(InputAction.CallbackContext context) {
        rawMovement = context.ReadValue<Vector2>();
    }

    private void OnShoot(InputAction.CallbackContext context) {
        mustShoot = true;
    }

    private void OnPause(InputAction.CallbackContext context) {
        if (Time.timeScale > 0) {
            Time.timeScale = 0;
            //pause audio
            AudioSource audio = System.Array.Find(
         FindObjectsByType<AudioSource>(),
         a => a.CompareTag("BGMusic"));
            audio.Pause();
            //showUI
            pauseTexts.SetActive(true);
        }
        else {
            //resumeaudio
            AudioSource audio = System.Array.Find(
       FindObjectsByType<AudioSource>(),
       a => a.CompareTag("BGMusic"));
            audio.UnPause();

            //showUI
            pauseTexts.SetActive(false);
            Time.timeScale = 1;


        }
    }



    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("EnemyBullet")) {
            AudioSource.PlayClipAtPoint(PlayerDamage, transform.position);
            Destroy(collision.gameObject);
            GameState.Instance.loseLive();
        }
        if (collision.CompareTag("EnemyShip")) {
            Instantiate(explosion, collision.transform.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(PlayerDamage, transform.position);
            Destroy(collision.gameObject);
            GameState.Instance.enemyKilled();
            GameState.Instance.loseLive();
        }

        if (collision.CompareTag("Rock")) {
            Instantiate(explosion, collision.transform.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(PlayerDamage, transform.position);
            Destroy(collision.gameObject);
            GameState.Instance.loseLive();
        }
        if (collision.CompareTag("Boss")) {
            Instantiate(explosion, collision.transform.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(PlayerDamage, transform.position);
            GameState.Instance.loseLive();
        }
    }
}
