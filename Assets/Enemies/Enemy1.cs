using UnityEngine;

public class Enemy : MonoBehaviour {

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float speed = -10;
    [SerializeField] private float lifetime = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Destroy(gameObject, lifetime);

    }

    // Update is called once per frame
    void Update() {
        transform.position = transform.position + Vector3.up * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(UnityEngine.Collider2D collision) {
        Destroy(gameObject);
    }
}
