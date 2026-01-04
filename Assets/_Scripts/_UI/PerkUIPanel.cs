using UnityEngine.UI;
using UnityEngine;
using TMPro;

/// <summary>
/// A panel with perk info, player can tap on it to choose and apply the perk.
/// </summary>
public class PerkUIPanel : MonoBehaviour {

    private Button applyButton;
    [SerializeField] private IPerk perk;
    [SerializeField] private Image perkIcon;
    [SerializeField] private TextMeshProUGUI perkName;
    [SerializeField] private TextMeshProUGUI perkDescription;

    private void Awake() {
        applyButton = GetComponent<Button>();
    }

    private void Start() {
        //if (perk!= null) Initialize(perk);
    }

    public void Initialize(IPerk perk) {
        this.perk = perk;
        applyButton.onClick.AddListener(OnPerkSelected);

        perkName.text = perk.GetName();
        perkDescription.text = perk.GetDescription();
        perkIcon.sprite = perk.GetIcon();
    }

    private void OnPerkSelected() {
        
        PerkManager.Instance.SelectPerkAndApply(perk);
    }
}
