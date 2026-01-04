using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WalletCoinsHUD : MonoBehaviour {

    [SerializeField] private TextMeshProUGUI walletText;

    private void OnEnable() {
        CoinManager.Instance.OnCoinsChanged += Refresh;
        Refresh(CoinManager.Instance.GetSessionCoins(), CoinManager.Instance.GetWalletCoins());
    }

    private void Refresh(int session, int wallet)
    {
        walletText.text = wallet.ToString();
    }

    private void OnDisable()
    {
        CoinManager.Instance.OnCoinsChanged -= Refresh;
    }

}
