using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameOverPopUp : MonoBehaviour {

    [SerializeField] TextMeshProUGUI earnedText;
    [SerializeField] Button menuButton;
    [SerializeField] Button rewardedButton;
    private TextMeshProUGUI menuRewardedButtonText;

    private void Awake() {
        menuRewardedButtonText = rewardedButton.GetComponentInChildren<TextMeshProUGUI>();
        menuButton.onClick.AddListener(GoToMenu);
        rewardedButton.onClick.AddListener(RewardedVideoCallback);
    }

    private void OnEnable() {
        CoinManager.Instance.OnCoinsChanged += Refresh;
        Refresh(CoinManager.Instance.GetSessionCoins(), CoinManager.Instance.GetWalletCoins());
    }

    private void Refresh(int session, int wallet) {
        earnedText.text = $"Ты заработал {session} монет!";
        menuRewardedButtonText.text = $"Забирай {session*2}!";
    }

    private void OnDisable() {
        CoinManager.Instance.OnCoinsChanged -= Refresh;
    }

    private void GoToMenu() {
        CoinManager.Instance.FlushSessionToWallet();
        LoadingManager.Instance.LoadSceneNoEquipment(LoadingManager.Scene.Menu);
    }
    // this is callback of rewarded video to double coins
    private void RewardedVideoCallback() {
        CoinManager.Instance.DoubleSessionCoins();
        GoToMenu();
    }

}
