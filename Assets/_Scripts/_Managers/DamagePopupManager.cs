using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagePopupManager : MonoBehaviour {

    public static DamagePopupManager Instance;
    [Header("Popup Settings")]
    [SerializeField] private Color normalDamageColor;
    [SerializeField] private Color criticalDamageColor;
    [SerializeField] private Color healingColor;

    [SerializeField] private float normalDamagePopupSize;
    [SerializeField] private float criticalDamagePopupSize;
    [SerializeField] private GameObject popupPrefab;
    [SerializeField] private int poolSize = 10;

    private Queue<GameObject> popupPool;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
            //DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }
    }

    private void Start() {

        popupPool = new Queue<GameObject>();
        for (int i = 0; i < poolSize; i++) {
            GameObject popup = Instantiate(popupPrefab);
            popup.SetActive(false);
            popupPool.Enqueue(popup);
        }
    }

    public void ShowDamage(Vector2 position, int damage, bool isCritical) {
        GameObject popup = GetPopup();
        popup.transform.position = position;
        popup.SetActive(true);
        Color color = normalDamageColor;
        float size = normalDamagePopupSize;
        if (isCritical) {
            color = criticalDamageColor;
            size = criticalDamagePopupSize;
        }
        popup.GetComponent<DamagePopup>().Setup(damage, color, size);
    }

    public void ShowHeal(Vector2 position, int heal) {
        GameObject popup = GetPopup();
        popup.transform.position = position;
        popup.SetActive(true);
        Color color = healingColor;
        float size = normalDamagePopupSize;
        
        popup.GetComponent<DamagePopup>().SetupHeal(heal, color, size);
    }

    private GameObject GetPopup() {
        if (popupPool.Count > 0) {
            return popupPool.Dequeue();
        } else {
            GameObject newPopup = Instantiate(popupPrefab);
            newPopup.SetActive(false);
            return newPopup;
        }
    }

    public void ReturnToPool(GameObject popup) {
        popup.SetActive(false);
        popupPool.Enqueue(popup);
    }

    private void OnDestroy() {
        if (Instance == this) {
            Instance = null;
        }
    }
}
