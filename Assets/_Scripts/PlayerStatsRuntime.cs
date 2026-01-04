using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStatsRuntime {

    public float speed;
    public float baseAimingRange;
    public float radiusOfSight;
    public float pullDropsDistance;

    public event Action OnStatsChanged;
    // Methods for modifications

    public void IncreaseSpeed(float value) {
        speed += value;
        OnStatsChanged?.Invoke();
    }

    public void IncreasePullDistance(float value) {
        pullDropsDistance += value;
        OnStatsChanged?.Invoke();
    }

    public void IncreaseAimingRange(float value) {
        baseAimingRange += value;
        OnStatsChanged?.Invoke();
    }

    public void IncreaseRadiusOfSight(float value) {
        radiusOfSight += value;
        OnStatsChanged?.Invoke();
    }


    // Constructor

    public PlayerStatsRuntime(UnitDataSO unitDataSO) {
        speed = unitDataSO.speed;
        baseAimingRange = unitDataSO.baseAimingRange;
        radiusOfSight = unitDataSO.radiusOfSight;
        pullDropsDistance = unitDataSO.pullDropsDistance;
    }

}
