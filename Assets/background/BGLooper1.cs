using UnityEngine;

public class InfiniteBackground : MonoBehaviour {
    public float speed = 2f;
    public float height = 10f;

    void Update() {
        // Mover el fondo hacia abajo
        transform.position += Vector3.down * speed * Time.deltaTime;

        // Si ha bajado toda su altura...
        if (transform.position.y <= -height) {
            // Volver a colocarlo encima del otro
            transform.position += Vector3.up * height * 2f;
        }
    }
}