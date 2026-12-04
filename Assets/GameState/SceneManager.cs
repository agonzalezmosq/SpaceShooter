using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour {
    public void LoadGame() {
        GameState.Instance.ResetGame();
        SceneManager.LoadScene("mainMap");
    }
}