using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour {

    [SerializeField] private Button resumeButton;
    [SerializeField] private Button goMenuButton;

    private void Awake() {

        resumeButton.onClick.AddListener(()=> ResumeGame());
        goMenuButton.onClick.AddListener(GoToMenu);
    }

    // On resume button pressed
    private void ResumeGame() {
        GameStateManager.Instance.UnPauseGame();
    }

    private void GoToMenu() {
        //Debug.Log("Go to menu button pressed");
        // Make a cinfirmation window

        // save all coins

        LoadingManager.Instance.LoadSceneNoEquipment(LoadingManager.Scene.Menu);

    }


}
