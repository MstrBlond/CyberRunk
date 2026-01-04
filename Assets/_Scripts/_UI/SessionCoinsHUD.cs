using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SessionCoinsHUD : MonoBehaviour {

    [SerializeField] private TextMeshProUGUI sessionText;

    private void OnEnable() {
        CoinManager.Instance.OnCoinsChanged += Refresh;
        Refresh(CoinManager.Instance.GetSessionCoins(), CoinManager.Instance.GetWalletCoins());
    }

    private void Refresh(int session, int wallet) {
        sessionText.text = session.ToString();
    }

    private void OnDisable() {
        CoinManager.Instance.OnCoinsChanged -= Refresh;
    }
}
