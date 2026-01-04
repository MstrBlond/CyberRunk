using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldController : MonoBehaviour {

    ///<Summary>
    /// Responsible for Shield visuals
    ///</Summary> 

    private HealthSystem playerHealthSystem;

    public void SetHealthSystem(GameObject player) {
        playerHealthSystem = player.GetComponent<HealthSystem>();
        SubscribeToHealthSystem();
    }

    private void SubscribeToHealthSystem() {

        if (playerHealthSystem != null) {
            
            playerHealthSystem.onShieldRemoved += onShieldRemoved;
            Debug.Log("PERKS: Shield controller subscribing too health system");
        }
    }

    private void onShieldRemoved() {
        Destroy(this.gameObject);
        Debug.Log("PERKS: Removing shield");
    }

    private void OnEnable() {
        SubscribeToHealthSystem();
    }

    private void OnDisable() {
        playerHealthSystem.onShieldRemoved -= onShieldRemoved;
    }

}
