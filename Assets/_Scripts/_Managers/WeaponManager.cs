using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class WeaponManager : MonoBehaviour {

    public static WeaponManager Instance;

    public List<EquipmentSlot> equipmentSlots; //TODO Find references on startInit

    private static bool isWeaponManagerReady = false;
    public static bool IsWeaponManagerReady { get => isWeaponManagerReady; private set => isWeaponManagerReady = value; }

    //[Header("Weapon slots")]
    //private List<GunHoldingPoint> gunHoldingPoints;

    private GameObject hero;
    [HideInInspector]
    public List<GunHoldingPoint> GunHoldingPoints;// { get => gunHoldingPoints; set => gunHoldingPoints = value; }

    public event Action OnWeaponEquipped;
    /// <summary>
    /// Try to equip weapon in first emty slot,
    /// if no slots free log message
    /// </summary>
    /// <param name="WeaponPrefab"> Weapon Prefab to equip.</param>
    /// <param name="InventoryItem"> InventoryItem to equip between scenes.</param>
    private void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        } else {
            Destroy(gameObject);
        }
        
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
        if (scene.name != LoadingManager.Scene.LoadingScreen.ToString() && scene.name != LoadingManager.Scene.Menu.ToString()) {
            StartInitialization();
        }
    }

    private void StartInitialization() {
        hero = GameObject.FindGameObjectWithTag("Player");
        equipmentSlots = new();
        equipmentSlots.AddRange(FindObjectsOfType<EquipmentSlot>());
        foreach (var slot in equipmentSlots) {
            slot.ClearSlot();
            Debug.Log($"WEAPON MANAGER: StartInitialization FindObjectsOfType<EquipmentSlot> found {equipmentSlots.Count} slots, {slot} setup complete.");
        }

        if (hero != null)
        {
            GunHoldingPoints = new List<GunHoldingPoint>(hero.GetComponentsInChildren<GunHoldingPoint>(true));
            foreach (var gunHoldingPoint in GunHoldingPoints)
            {
                //Debug.Log("gunHoldingPoint " + gunHoldingPoint.name);
            }
        }
        else
        {
            Debug.LogError(hero is null);
        }
        IsWeaponManagerReady = true;
    }

    // TODO Remove this method
    public void EquipWeapon(Transform weaponPrefab) {

        foreach (GunHoldingPoint slot in GunHoldingPoints) {
            if (slot.IsFree) {
                slot.EquipWeapon(weaponPrefab);
                OnWeaponEquipped?.Invoke();
                return;
            }
        }
        // No free slots
        //Debug.Log("No free slots");
    }

    // This method equips weapons and usables in the level
    public void EquipItem(InventoryItem item) {
        // This will also equip Usables
        
        switch (item.inventoryItemSO.GetItemType())
        {
            default:Debug.Log("Cant't recognize the type of Item");
                break;

            case ItemType.Weapon:
                foreach (GunHoldingPoint slot in GunHoldingPoints)
                {
                    if (slot.IsFree)
                    {
                        if (slot.CanEquipHere(item))
                        {
                            slot.EquipWeapon(item);
                            //OnWeaponEquipped?.Invoke();
                            return;
                        }

                    }
                    else
                    {
                        // No free slots
                       // Debug.Log($"{slot} has No free slots");
                    }
                }
                break;

            case ItemType.Usable:
                foreach (var equipmentSlot in equipmentSlots) {
                    
                    if (equipmentSlot.GetEquippedItem() == null) {
                        equipmentSlot.gameObject.SetActive(true);
                        equipmentSlot.EquipItem(item);
                        Debug.Log($"WEAPON MANAGER: EquiopItem(): {equipmentSlot} got item equipped.");
                        return;
                    }
                }
                break;
        }
        // FIXME Why code below doesn't run??
        foreach (EquipmentSlot slot in equipmentSlots) {
            
            if (!slot.HasItemEquipped()) {
                slot.gameObject.SetActive(false);
                Debug.Log("WEAPON MANAGER: Deactivating unused slots");
            }
        }
        OnWeaponEquipped?.Invoke();
    }
    private void OnDisable(){
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

}
