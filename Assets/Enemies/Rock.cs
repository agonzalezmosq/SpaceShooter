using UnityEngine;

public class Rock : MonoBehaviour {

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] public float speed = -5;
    [SerializeField] public float lifetime = 30;
    [SerializeField] private Transform visualsParent;
    [SerializeField] public float rotationSpeed = 100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

        Destroy(gameObject, lifetime);
        Vector3 targetPosition = transform.position + new Vector3(0, -8, 0);
        selectRandomVisual();

    }

    private void selectRandomVisual() {
        int index = UnityEngine.Random.Range(0, visualsParent.childCount);
        visualsParent.GetChild(index).gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update() {
        transform.position = transform.position + Vector3.up * speed * Time.deltaTime;
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }

    private bool isOutsideCamera(Vector3 position) {
        Vector3 viewPosition = Camera.main.WorldToViewportPoint(position);
        return viewPosition.x < 0 || viewPosition.x > 1 || viewPosition.y < 0 || viewPosition.y > 1;
    }

    private void OnTriggerEnter2D(UnityEngine.Collider2D collision) {



    }
}

