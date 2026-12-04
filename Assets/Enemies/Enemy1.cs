using UnityEngine;

public class Enemy : MonoBehaviour {

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float speed = -10;
    Vector3 targetPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        targetPosition = transform.position + new Vector3(0, -5, 0);

    }

    // Update is called once per frame
    void Update() {
        if (targetPosition.y < transform.position.y) {
            transform.position = transform.position + Vector3.up * speed * Time.deltaTime;
        }
    }

    private bool isOutsideCamera(Vector3 position) {
        Vector3 viewPosition = Camera.main.WorldToViewportPoint(position);
        return viewPosition.x < 0 || viewPosition.x > 1 || viewPosition.y < 0 || viewPosition.y > 1;
    }

    private void OnTriggerEnter2D(UnityEngine.Collider2D collision) {

        if (!isOutsideCamera(transform.position)) {
            Destroy(collision.gameObject);
            Destroy(gameObject);
            GameState.Instance.enemyKilled();

        }
    }
}
