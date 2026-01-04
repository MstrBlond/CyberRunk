using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName ="Perks/Sheild Perk")]

public class PerkShieldSO : PerkDataSO {

    [Header("Sheild settings")]
    public int shieldAmount = 30;
    [SerializeField] GameObject shieldPrefab;
    // FIXME Fix this shield!!!
    public void ApplyPerk()
    {
        //// add shield to player
        //HealthSystem playerHealthSystem = player.GetComponent<HealthSystem>();

        //// Remove old shield TODO or make them stackable
        //playerHealthSystem.RemoveShield();

        //UnityEngine.Transform sheildPosition = player.transform.Find("ShieldPos");
        //// TODO make a method on player that returns that transform

        //GameObject shield = Instantiate(shieldPrefab, sheildPosition.position, Quaternion.identity, player.transform);
        //// Создали щит
        //if (shield.TryGetComponent<ShieldController>(out ShieldController shieldController))
        //{
        //    shieldController.SetHealthSystem(player);
        //}
        //playerHealthSystem.ApplyShield(shieldAmount);
    }

}
