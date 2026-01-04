using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UsableSlotVisual : MonoBehaviour {

    private UsableInGameSlot usableInGameSlot;

    [SerializeField] private Image cooldownVisual;
    private IHasProgress hasProgress;


    private void Awake() {
        usableInGameSlot = GetComponent<UsableInGameSlot>();
        cooldownVisual.fillAmount = 0f;
    }

    private void OnEnable() {
        usableInGameSlot.onSlotEquipped += UsableInGameSlot_onSlotEquipped;
    }

    private void UsableInGameSlot_onSlotEquipped() {
        Initialize();
    }

    private void Initialize() {
        hasProgress = usableInGameSlot.GetIHasProgress();
        if (hasProgress != null) hasProgress.OnProgressChanged += HasProgress_OnProgressChanged;
    }

    private void HasProgress_OnProgressChanged(object sender, IHasProgress.OnProgressChangedEventArgs e) {
        cooldownVisual.fillAmount = 1f - e.progressNormalized;
    }

    private void OnDisable() {
        usableInGameSlot.onSlotEquipped -= UsableInGameSlot_onSlotEquipped;
        if (hasProgress != null) hasProgress.OnProgressChanged -= HasProgress_OnProgressChanged;
    }
}
