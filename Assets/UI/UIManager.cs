using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour {
    [SerializeField] Image progressBar;
    [SerializeField] TextMeshProUGUI levelNumber;
    [SerializeField] TextMeshProUGUI livesNumber;

    [Header("Lives Sprites")]
    [SerializeField] Image live1;
    [SerializeField] Image live2;
    [SerializeField] Image live3;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

    }

    // Update is called once per frame
    void Update() {


        progressBar.fillAmount = (float)GameState.Instance.enemiesKilledThisLevel / (float)GameState.Instance.enemiesPerLevel;

        levelNumber.text = GameState.Instance.level.ToString();
        livesNumber.text = GameState.Instance.lives.ToString();

        switch (GameState.Instance.lives) {
            case 3:
                live1.gameObject.SetActive(true);
                live2.gameObject.SetActive(true);
                live3.gameObject.SetActive(true);

                break;
            case 2:
                live1.gameObject.SetActive(true);
                live2.gameObject.SetActive(true);
                live3.gameObject.SetActive(false);
                break;
            case 1:
                live1.gameObject.SetActive(true);
                live2.gameObject.SetActive(false);
                live3.gameObject.SetActive(false);
                break;
        }

    }
}
