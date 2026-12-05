using System.Collections;
using UnityEngine;

public class RockSpawner : MonoBehaviour {
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject RockPreFab;
    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;
    void Start() {
        StartCoroutine(InstantiateCoroutine());
    }


    IEnumerator InstantiateCoroutine() {

        while (true) {
            yield return new WaitForSeconds(1f);

            float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = Random.Range(topLeft.position.y, bottomRight.position.y);
            float randSpeed = Random.Range(-1, -4);
            float randRotationSpeed = Random.Range(50, 200);
            Vector3 instantiationPosition = new Vector3(randX, randY, 0);

            GameObject newRock = Instantiate(RockPreFab, instantiationPosition, Quaternion.identity);
            if (newRock.TryGetComponent<Rock>(out Rock rockComponent)) {
                rockComponent.speed = randSpeed;
                rockComponent.rotationSpeed = randRotationSpeed;
                rockComponent.lifetime = 15 / -randSpeed;
            }

        }
    }
    // Update is called once per frame
    void Update() {

    }
}
