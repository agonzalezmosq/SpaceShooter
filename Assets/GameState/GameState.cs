using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameState : MonoBehaviour {
    public static GameState Instance { get; private set; }

    [SerializeField] public int enemiesPerLevel = 10;
    [SerializeField] int levelsToWin = 3;
    [SerializeField] public int lives = 3;
    [SerializeField] float audioPitch = 1;
    [SerializeField] public int initialBossHPNumber = 30;
    [SerializeField] public int currentBossHPNumber = 30;


    [SerializeField] AudioClip defeatSound;



    public int enemiesKilled = 0;
    public int enemiesKilledThisLevel = 0;
    public int level = 1;
    public Boolean bossHidden = true;
    public Boolean bossKilled = false;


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

            AudioSource audio = System.Array.Find(
            FindObjectsByType<AudioSource>(),
            a => a.CompareTag("BGMusic"));
            audio.pitch = audioPitch * (0.9f + (0.1f * level));



            if (level >= levelsToWin) {
                bossHidden = false;


            }
            enemiesKilledThisLevel = 0;
        }
        if (bossKilled) {
            SceneManager.LoadScene("gameWin");
        }
    }

    public void ResetGame() {

        enemiesKilled = 0;
        enemiesKilledThisLevel = 0;
        bossHidden = true;
        bossKilled = false;
        level = 1;
        lives = 3;
        currentBossHPNumber = initialBossHPNumber;
        audioPitch = 1;
        Time.timeScale = 1f;


    }

    public void loseLive() {
        lives--;
        if (lives == 0) {
            StartCoroutine(playerDeathSequence());
        }
    }



    private IEnumerator playerDeathSequence() {

        AudioSource audio = System.Array.Find(
          FindObjectsByType<AudioSource>(),
          a => a.CompareTag("BGMusic"));
        audio.Stop();




        Time.timeScale = 0f;
        AudioSource.PlayClipAtPoint(defeatSound, transform.position);
        yield return new WaitForSecondsRealtime(2f);
        SceneManager.LoadScene("gameLost");

    }

}