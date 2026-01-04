using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class CoinManager : MonoBehaviour {

    public static CoinManager Instance;

    [Header("Debug")]
    [SerializeField] private int sessionCoins = 0;
    [SerializeField] private int walletCoins = 0;

    public event Action<int, int> OnCoinsChanged;

    private const string WALLET_KEY = "WALLET_COINS";


    private void Awake() {

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            walletCoins = PlayerPrefs.GetInt(WALLET_KEY, 0);
            Notify();
        } else {
            Destroy(gameObject);
        }
    }

    // ----- Public API -----

    public void AddSessionCoins(int amount) {
        sessionCoins += amount;
        Notify();
    }

    public int GetSessionCoins() => sessionCoins;
    public int GetWalletCoins() => walletCoins;

    // called by rewarded video callback
    public void DoubleSessionCoins() {
        sessionCoins *= 2;
        Notify();
    }

    // called when level finishes
    public void FlushSessionToWallet() {
        walletCoins += sessionCoins;
        sessionCoins = 0;
        SaveWallet();
        Notify();
    }


    // ----- helpers -----

    private void SaveWallet() {
        PlayerPrefs.SetInt(WALLET_KEY, walletCoins);
        PlayerPrefs.Save();
    }

    private void Notify() {
        OnCoinsChanged?.Invoke(sessionCoins, walletCoins);
    }
}
