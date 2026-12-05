using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour {
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject Enemy1PreFab;
    [SerializeField] GameObject EnemyLeftDiagonalPreFab;
    [SerializeField] GameObject EnemyRightDiagonalPreFab;
    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;
    [SerializeField] float spawnRate = 4;



    void Start() {
        StartCoroutine(InstantiateCoroutine());
    }


    IEnumerator InstantiateCoroutine() {

        while (GameState.Instance.bossHidden) {
            spawnEnemy();
            yield return new WaitForSeconds(spawnRate - GameState.Instance.level);


        }
    }
    // Update is called once per frame
    void Update() {

    }

    void spawnEnemy() {
        float minX = topLeft.position.x;
        float maxX = bottomRight.position.x;

        if (GameState.Instance.level == 1) {
            float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

            Vector3 instantiationPosition = new Vector3(randX, randY, 0);
            Instantiate(Enemy1PreFab, instantiationPosition, Quaternion.identity);

        }
        else {
            int enemytoSpawn = Random.Range(0, 3);
            switch (enemytoSpawn) {
                case 0:

                    float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
                    float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

                    Vector3 instantiationPosition = new Vector3(randX, randY, 0);
                    Instantiate(Enemy1PreFab, instantiationPosition, Quaternion.identity);

                    break;

                case 1:

                    float rightThirdMinX = Mathf.Lerp(minX, maxX, 2f / 3f);


                    float randX2 = Random.Range(rightThirdMinX, maxX);
                    float randY2 = Random.Range(topLeft.position.y, bottomRight.position.y);

                    Vector3 instantiationPosition2 = new Vector3(randX2, randY2, 0);
                    Instantiate(EnemyLeftDiagonalPreFab, instantiationPosition2, Quaternion.identity);
                    break;

                case 2:
                    float leftThirdMaxX = Mathf.Lerp(minX, maxX, 1f / 3f);

                    float randX3 = Random.Range(minX, leftThirdMaxX);
                    float randY3 = Random.Range(topLeft.position.y, bottomRight.position.y);

                    Vector3 instantiationPosition3 = new Vector3(randX3, randY3, 0);
                    Instantiate(EnemyRightDiagonalPreFab, instantiationPosition3, Quaternion.identity);

                    break;

            }
        }
    }
}
