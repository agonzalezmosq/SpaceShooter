using UnityEngine;

public class RightDiagonalShot : MonoBehaviour {

    [SerializeField] private float speed = 3;
    [SerializeField] private float lifetime = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Destroy(gameObject, lifetime);

    }

    // Update is called once per frame
    void Update() {
        Vector3 direction = (Vector3.down + Vector3.right).normalized;
        transform.position = transform.position + direction * speed * Time.deltaTime;
    }
}
