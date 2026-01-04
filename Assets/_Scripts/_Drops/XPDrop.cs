using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XPDrop : MonoBehaviour, IDroppable {
    [SerializeField] private int xpValue;
    
    public void Initialize(int xp) {
        xpValue = xp;
    }

    public void Pickup() {
        XPManager.Instance.AddXP(xpValue);
        DropsPool.Instance.ReturnBrainToPool(this);
        Debug.Log("XP DROP: hero picked up a brain!");
    }

    public Transform GetTransform() => transform;

}
