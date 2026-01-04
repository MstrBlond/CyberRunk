using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour {

    public enum Scene {
        LoadingScreen,
        Menu,
        Level_1,

    }

    public static LoadingManager Instance;

    void Awake() {

        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }

    }

    public void LoadSceneNoEquipment(Scene targetScene) {
        StartCoroutine(LoadSceneCoroutine(targetScene));
    }

    public void LoadSceneWithEquipment(Scene targetScene, List<InventoryItem> equippedItems) {
        StartCoroutine(LoadSceneCoroutine(targetScene, equippedItems));
    }

    private IEnumerator LoadSceneCoroutine(Scene targetScene, List<InventoryItem> equippedItems = null) {
        // Load Loading Scene
        yield return SceneManager.LoadSceneAsync(Scene.LoadingScreen.ToString());

        // Save the equipment
        if (equippedItems != null) {
            EquipmentTransferManager.Instance.SetEquippedItems(equippedItems);
        }

        SceneManager.sceneLoaded += OnSceneLoaded;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(targetScene.ToString());

        // Load target Scene
        yield return asyncLoad;

    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) {
        // Equip weapons
        if (scene.name != Scene.Menu.ToString()) {

            EquipmentTransferManager.Instance.EquipItemsInGame();

        } else if (scene.name == Scene.Menu.ToString()) {

        }

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
