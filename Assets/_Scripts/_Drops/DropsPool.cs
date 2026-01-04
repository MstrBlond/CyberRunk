using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropsPool : MonoBehaviour {

    public static DropsPool Instance;

    [SerializeField] CoinDrop coinPrefab;
    [SerializeField] private int coinInitialSize = 100;

    [SerializeField] XPDrop brainPrefab;
    [SerializeField] private int brainInitialSize = 100;

    private Queue<CoinDrop> coinPool = new();
    private Queue<XPDrop> brainPool = new();

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(gameObject);
        }

        for (int i = 0; i < coinInitialSize; i++) {
            CoinDrop coin = Instantiate(coinPrefab, transform);
            coinPool.Enqueue(coin);
            coin.gameObject.SetActive(false);
        }

        for (int i = 0; i < brainInitialSize; i++)
        {
            XPDrop brain = Instantiate(brainPrefab, transform);
            brainPool.Enqueue(brain);
            brain.gameObject.SetActive(false);
        }
    }

    public CoinDrop RequestCoin(int value, Vector2 spawnPosition) {

        CoinDrop coin;
        if (coinPool.Count > 0) {
            coin = coinPool.Dequeue();
        } else {
            coin = Instantiate(coinPrefab, transform);
        }

        coin.gameObject.SetActive(true);
        coin.Initialize(value);
        coin.transform.position = spawnPosition;
        return coin;
    }

    public void ReturnCoinToPool(CoinDrop coin) {
        coinPool.Enqueue(coin);
        coin.gameObject.SetActive(false);
    }

    public XPDrop RequestBrain(int xp, Vector2 spawnPosition) {
        XPDrop brain;
        if (brainPool.Count > 0)
        {
            brain = brainPool.Dequeue();
        }
        else
        {
            brain = Instantiate(brainPrefab, transform);
        }

        brain.gameObject.SetActive(true);
        brain.Initialize(xp);
        brain.transform.position = spawnPosition;
        return brain;
    }

    public void ReturnBrainToPool(XPDrop brain) {
        brainPool.Enqueue(brain);
        brain.gameObject.SetActive(false);
    }






    //private void OnDestroy() { 
    //    if (Instance == this) {
    //        Instance = null;
    //    }
    //}
}
