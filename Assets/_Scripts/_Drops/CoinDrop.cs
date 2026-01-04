using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinDrop : MonoBehaviour, IDroppable {
    private int coinValue;

    public void Initialize(int value) {
        coinValue = value;
    }

    public void Pickup() {
        CoinManager.Instance.AddSessionCoins(coinValue);
        DropsPool.Instance.ReturnCoinToPool(this);
        Debug.Log("COIN DROP: hero picked up a coin!");
    }

    public Transform GetTransform() => transform;

}
