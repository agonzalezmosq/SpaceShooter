using UnityEngine;
public class GameState : MonoBehaviour {
    public static GameState Instance { get; private set; }

    [SerializeField] public int enemiesPerLevel = 10;

    public int enemiesKilled = 0;
    public int enemiesKilledThisLevel = 0;
    public int level = 1;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public void enemyKilled() {
        ++enemiesKilled;
        ++enemiesKilledThisLevel;
        if (enemiesKilledThisLevel > 0 && enemiesKilledThisLevel % enemiesPerLevel == 0) {
            ++level;
            enemiesKilledThisLevel = 0;
        }
    }

    public void ResetGame() {

        enemiesKilled = 0;
    }
}