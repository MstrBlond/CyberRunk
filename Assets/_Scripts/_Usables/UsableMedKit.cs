using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UsableMedKit : IUsable, IHasProgress {

    private GameObject player;

    public int healAmount;
    public bool healFull;

    FunctionTimer coolDownTimer;
    public float rechargeTime;
    private bool isRecharging;

    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnProgressChanged;

    // Constructor
    public UsableMedKit(UsableMedKitSO data) {

        this.healAmount = data.healAmount;
        this.healFull = data.healFull;
        this.rechargeTime = data.rechargeTime;
        isRecharging = false;
    }

    public void Initialize(GameObject playerGO) {
        this.player = playerGO;
    }

    public void UseItem() {
        if (isRecharging) return;

        HealthSystem healthSystem = player.GetComponent<HealthSystem>();
        if (healthSystem == null) return;

        if (healFull)
        {
            healthSystem.HealFull();
        }
        else
        {
            healthSystem.Heal(healAmount);
        }

        isRecharging = true;
        coolDownTimer = FunctionTimer.Create(EndCooldown, rechargeTime);
        // 0f discharged, 1f fully charged
        BroadcastProgress(0f);
    }

    private void EndCooldown() {
        isRecharging = false;
        coolDownTimer = null;
        BroadcastProgress(1f);
    }
    // Update called from external Usables manager
    public void TickUpdate() {
        if (coolDownTimer != null && isRecharging) {
            float progress = coolDownTimer.GetProgressNormalized();
            BroadcastProgress(progress);
        }
    }

    private void BroadcastProgress(float progress) {
        OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs { progressNormalized = progress }) ;
    }
}
