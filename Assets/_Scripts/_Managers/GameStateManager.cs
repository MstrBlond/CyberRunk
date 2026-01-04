using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameStateManager : MonoBehaviour {

    public enum State {
        GamePlaying,
        Pause,
        GameOver
    }

    public static GameStateManager Instance;
    [SerializeField] private Button pauseButton;
    [SerializeField] private GameObject pauseWindow;
    [SerializeField] private GameObject gameOverWindow;
     
    private HealthSystem heroHS;

    private State currentGameState;

    private bool isGamePaused;

    public bool IsGamePaused { get => isGamePaused; private set => isGamePaused = value; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
            //DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }
        currentGameState = State.GamePlaying;
        pauseWindow.SetActive(false);
        gameOverWindow.SetActive(false);
        pauseButton.onClick.AddListener(() => PauseGame());
    }

    private void Start() {
        //TODO FINDING HERO abstract helper
        heroHS = GameObject.FindWithTag("Player").GetComponent<HealthSystem>();
        heroHS.onDieCallback += HeroHS_onDieCallback;
    }

    private void OnDestroy() {
        if (Instance == this) {
            Instance = null;
        }
    }

    private void OnDisable() {
        heroHS.onDieCallback -= HeroHS_onDieCallback;
    }

    //------ Public API ------

    private void HeroHS_onDieCallback(GameObject heroGO) {
        GameOver();
    }

    public void GameOver() {
        if (currentGameState == State.GameOver) return;
        currentGameState = State.GameOver;
        gameOverWindow.SetActive(true);
    }

    public void PauseGame() {
        currentGameState = State.Pause;
        IsGamePaused = true;
        Time.timeScale = 0f;
        pauseWindow.SetActive(true);
    }

    public void UnPauseGame() {
        currentGameState = State.GamePlaying;
        IsGamePaused = false;
        Time.timeScale = 1f;
        pauseWindow.SetActive(false);
    }


}
