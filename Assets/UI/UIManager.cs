using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour {
    [SerializeField] Image progressBar;
    [SerializeField] TextMeshProUGUI levelNumber;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

    }

    // Update is called once per frame
    void Update() {


        progressBar.fillAmount = (float)GameState.Instance.enemiesKilledThisLevel / (float)GameState.Instance.enemiesPerLevel;

        levelNumber.text = GameState.Instance.level.ToString();

    }
}
