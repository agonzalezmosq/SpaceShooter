using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour {
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject Enemy1PreFab;
    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;
    [SerializeField] float spawnRate = 4;

    void Start() {
        StartCoroutine(InstantiateCoroutine());
    }


    IEnumerator InstantiateCoroutine() {

        while (true) {
            yield return new WaitForSeconds(spawnRate - GameState.Instance.level);
            spawnEnemy();

        }
    }
    // Update is called once per frame
    void Update() {

    }

    void spawnEnemy() {
        float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
        float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

        Vector3 instantiationPosition = new Vector3(randX, randY, 0);
        Instantiate(Enemy1PreFab, instantiationPosition, Quaternion.identity);
    }
}
