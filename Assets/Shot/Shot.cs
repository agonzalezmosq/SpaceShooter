using UnityEngine;

public class Shot : MonoBehaviour {

    [SerializeField] private float speed = 5;
    [SerializeField] private float lifetime = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Destroy(gameObject, lifetime);

    }

    // Update is called once per frame
    void Update() {
        transform.position = transform.position + Vector3.up * speed * Time.deltaTime;
    }
}
