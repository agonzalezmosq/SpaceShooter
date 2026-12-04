using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour {
    [Header("Shot")]
    [SerializeField] GameObject ShotPreFab;
    [SerializeField] Transform shootPosition;


    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shoot;
    [SerializeField] InputActionReference bomb;

    private Boolean mustShoot = false;

    Vector2 rawMovement;

    private void Awake() {

    }

    private void OnEnable() {
        move.action.Enable();
        shoot.action.Enable();
        bomb.action.Enable();

        move.action.performed += OnMove;
        move.action.started += OnMove;
        move.action.canceled += OnMove;


        shoot.action.started += OnShoot;



    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

    }

    // Update is called once per frame
    void Update() {
        if (mustShoot) {
            mustShoot = false;
            Instantiate(ShotPreFab, shootPosition.position, Quaternion.identity);
        }
        transform.position += (Vector3)rawMovement * 10f * Time.deltaTime;

    }

    private void OnDisable() {
        move.action.Disable();
        shoot.action.Disable();
        bomb.action.Disable();

        move.action.performed -= OnMove;
        move.action.started -= OnMove;
        move.action.canceled -= OnMove;


        shoot.action.started -= OnShoot;


    }


    private void OnMove(InputAction.CallbackContext context) {
        rawMovement = context.ReadValue<Vector2>();
    }

    private void OnShoot(InputAction.CallbackContext context) {
        mustShoot = true;
    }
}
