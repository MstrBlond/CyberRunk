using UnityEngine;

public class UnitDataHolder : MonoBehaviour {
    public UnitDataSO unitDataSO; // Keep it public because enemies use it directly
    private PlayerStatsRuntime playerStatsRuntime;

    public PlayerStatsRuntime PlayerStatsRuntime { get => playerStatsRuntime; private set => playerStatsRuntime = value; }

    public void Awake() {
        PlayerStatsRuntime = new(unitDataSO);
        if (PlayerStatsRuntime == null) Debug.Log($"UnitDataHolder {this.name} can't find unitDataSO");
    }
}
