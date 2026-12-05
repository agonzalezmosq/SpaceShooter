using UnityEngine;
using UnityEngine.SceneManagement;
public class GameState : MonoBehaviour {
    public static GameState Instance { get; private set; }

    [SerializeField] public int enemiesPerLevel = 10;
    [SerializeField] int levelsToWin = 3;
    [SerializeField] public int lives = 3;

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
            if (level >= levelsToWin) {
                SceneManager.LoadScene("gameWin");
            }
            enemiesKilledThisLevel = 0;
        }
    }

    public void ResetGame() {

        enemiesKilled = 0;
        enemiesKilledThisLevel = 0;
        level = 1;
    }

    public void loseLive() {
        lives--;

    }
}