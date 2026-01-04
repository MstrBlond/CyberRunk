using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpWindow : MonoBehaviour {

    [SerializeField] private PerkUIPanel perkPanelPrefab;
    [SerializeField] private Transform perkUIPanelContainer;


    public void DisplayPerks(List<IPerk> perks) {

        foreach (Transform child in perkUIPanelContainer) {
            Destroy(child.gameObject);
        }

        foreach (var perk in perks) {
            PerkUIPanel perkUIPanel = Instantiate(perkPanelPrefab, perkUIPanelContainer);
            perkUIPanel.Initialize(perk);
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(perkUIPanelContainer.GetComponent<RectTransform>());
    }
}
