using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XPManager : MonoBehaviour {

    public static XPManager Instance;

    public event Action<int> onNewLevelAchieved;
    public event Action<int, int> onXPChanged;

    [SerializeField] private int currentXP = 0;
    [SerializeField] private int xpToNextLevel = 10;
    [SerializeField] private int currentLevel =1;

    [Header("Xp gaining settings")]
    [SerializeField] int baseXP;
    [SerializeField] float growthFactor;


    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(gameObject);
        }
    }

    public void AddXP(int amount) {
        currentXP += amount;

        while (currentXP >= xpToNextLevel) {
            currentXP -= xpToNextLevel;
            currentLevel++;
            xpToNextLevel = CalculateNextLevelRequirement(currentLevel);
            onNewLevelAchieved?.Invoke(currentLevel);
        }
        onXPChanged?.Invoke(currentXP, xpToNextLevel);
    }

    private int CalculateNextLevelRequirement(int nextLevel) {
        return Mathf.RoundToInt(Mathf.Pow(nextLevel, growthFactor) * baseXP); 
    }

    public float GetXPNormalized() {
        return (float)currentXP / xpToNextLevel;
    }

    public int GetCurrentLevel() {
        return currentLevel;
    }

    public int GetCurrentXP() {
        return currentXP;
    }

    public int GetXPToNextLevel() {
        return xpToNextLevel;
    }


    // Hack

    public void HACKLevelUp() {
        AddXP(GetXPToNextLevel() - GetCurrentXP());
        //Debug.Log($"XP MANAGER HACK: levelup; {GetXPToNextLevel() - GetCurrentXP()} xp added");
    }


    private void OnDestroy() {
        if (Instance == this) {
            Instance = null;
        }
    }

}
