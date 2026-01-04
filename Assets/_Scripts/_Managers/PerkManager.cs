using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PerkManager : MonoBehaviour {
    /// <Summary>
    /// Responsible for giving active perks, such as shields, flying stuff around player
    /// Stores all perks and randomly give options to chose from
    /// </Summary>

    public static PerkManager Instance;
    [SerializeField] GameObject player;

    [Header("Perks settings")]
    [Tooltip("How often a special perk will be offered. (for ex. 3 - every 3 level ups - 3,6,9 etc)")]
    [SerializeField] private int specialPerkEachlevel = 3;

    [Header("Level up kickback settings")]
    [SerializeField] private float knockbackRadius = 3f;
    [SerializeField] private float knockbackDistance = 1.5f;


    [SerializeField] private float levelUpWindowDelay = 0.5f;
    [SerializeField] private LevelUpWindow LevelUpWindow;


    public List<PerkCategory> perkCategories; // List of all categories of perks created in inspector
    
    private List<IPerk> availablePerks = new();

    public event Action OnLevelUpped;

    private Queue<Action> levelUpQueue;
    private bool isProcessingQueue = false;
    private bool isSpecialLevel;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
            //DontDestroyOnLoad(gameObject);
            levelUpQueue = new();
        } else {
            Destroy(gameObject);
        }
    }

    private void Start() {
        LevelUpWindow.gameObject.SetActive(false);
        Time.timeScale = 1f;

        XPManager.Instance.onNewLevelAchieved += XPManager_onNewLevelAchieved;

        foreach (var perkCategory in perkCategories) {
            perkCategory.Initialize();
        }

    }
    
    private void XPManager_onNewLevelAchieved(int achievedLevel) {
        if (achievedLevel % specialPerkEachlevel == 0) {
            isSpecialLevel = true;
        } else {
            isSpecialLevel = false;
        }
        KnockbackEnemies();
        EnqueueLevelUp(isSpecialLevel);
    }

    public void EnqueueLevelUp(bool isSpecial) {

        levelUpQueue.Enqueue(() => StartCoroutine(OfferPerksCoroutine(isSpecial)));
        if (!isProcessingQueue) {
            ContinueProcessingLevelUps();
        }
    }

    private void ContinueProcessingLevelUps() {
        if (levelUpQueue.Count > 0) {
            isProcessingQueue = true;
            var next = levelUpQueue.Dequeue();
            next.Invoke(); // Start the coroutine
        } else {
            isProcessingQueue = false;
        }
    }

    private IEnumerator OfferPerksCoroutine(bool isSpecialLevel) {
        OnLevelUpped?.Invoke(); // For vfx and sfx to be played and knock back effect to be applied

        yield return new WaitForSecondsRealtime(levelUpWindowDelay);
        //Time.timeScale = 0f;

        OfferPerks(isSpecialLevel);
    }

    public void OfferPerks(bool isLevelSpecial) {

        availablePerks.Clear();
        
        List<PerkCategory> randomCategories = new List<PerkCategory>();

        // first sort out available categories
        List<PerkCategory> availableCategories = new();

        foreach (var category in perkCategories) {
            if (category.IsAvailable && category.IsSpecialCategory == isLevelSpecial) {
                availableCategories.Add(category);
            }
        }
        Debug.Log($"PERK MANAGER:isLevelSpecial is set on {isLevelSpecial}. ");
        Debug.Log($"PERK MANAGER: available categories contains {availableCategories.Count} categories.");
        // pick 3 random categories

        // Если доступных категорий меньше 3, то добавляем их все
        int categoriesToPick = Mathf.Min(availableCategories.Count, 3); // Убедимся, что не пытаемся взять больше, чем доступно

        // Выбираем случайные категории из доступных
        for (int i = 0; i < categoriesToPick; i++) {

            int randomIndex = UnityEngine.Random.Range(0, availableCategories.Count);
            PerkCategory selectedCategory = availableCategories[randomIndex];
            randomCategories.Add(selectedCategory);
            availableCategories.Remove(selectedCategory); // Удаляем выбранную категорию, чтобы не выбрать её снова
        }


        // pick lowest level perk in each category
        foreach (PerkCategory category in randomCategories) {
            IPerk lowestLevelPerk = category.GetLowestLevelPerk();
            if (lowestLevelPerk != null) {
                availablePerks.Add(lowestLevelPerk);
            }
        }
        

        // Display the perks in Perk UI Panel
        if (availablePerks.Count > 0) {
            DisplayPerks(availablePerks, isSpecialLevel);
            //Debug.Log($"PERK MANAGER: available perks list count = {availablePerks.Count}");
        } else {
            Debug.Log("PERK MANAGER: No perks available to chose from. LevelUp Window hasn't been shown!");
            ContinueProcessingLevelUps();
        }

    }



    public void SelectPerkAndApply(IPerk selectedPerk) {
        selectedPerk.ApplyPerk();
        //selectedPerks.Clear(); HACK maybe this list is not needed
        //selectedPerks.Add(selectedPerk);

        // Increase the level of perk/ we don't know to which category it belongs

        foreach(PerkCategory category in perkCategories) {

            if (category.perks.Contains(selectedPerk)) {
                category.UpgradePerk();
                Debug.Log($"PERK MANAGER: {category.GetCategoryName()} UpgradePerk() done!");
                break;
            }

        }
        LevelUpWindow.gameObject.SetActive(false);
        Time.timeScale = 1f;
        ContinueProcessingLevelUps();
    }

    private void DisplayPerks(List<IPerk> availablePerks, bool isSpecialLvlWindow) {
        Time.timeScale = 0f;
        LevelUpWindow.gameObject.SetActive(true);
        if (isSpecialLvlWindow) {
            //TODO add some effects to emphasize that level is special. maybe particles
        }
        LevelUpWindow.DisplayPerks(availablePerks);
    }

    // TODO Move KnockBack to Hero!
    private void KnockbackEnemies() {
        if (player == null) {
            Debug.Log("PERK MANAGER: player hasn't been assigned");
            return;
        }

        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.transform.position, knockbackRadius);

        foreach (var collider in colliders) {
            if (collider.TryGetComponent(out IKnockbackable enemy) && !collider.isTrigger) {
                Vector2 dir = (collider.transform.position - player.transform.position).normalized;
                enemy.Knockback(dir, knockbackDistance);
                //Debug.Log($"PERK MANAGER: {enemy.name} got knockedback.");
            }
        }
    }

    public void EnableCategoryByName(string catName) {
        foreach (PerkCategory perkCategory in perkCategories) {
            if (perkCategory.GetCategoryName() == catName) {
                perkCategory.ChangeAvailability(true);
                return;
            }
        }
    }

    private void OnDestroy() {
        if (Instance == this) {
            Instance = null;
        }
    }
}
