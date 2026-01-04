using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour {

    [SerializeField] private HealthSystem healthSystem;
    [SerializeField] private Transform barFill;
    [SerializeField] private Color greenColor;
    [SerializeField] private Color redColor;
    [SerializeField] private TextMeshProUGUI hpAmount;

    private Coroutine lerpCoroutine;
    private float lerpDuration = 0.25f;

    private void Start() {
        if (healthSystem == null) {
            healthSystem = GameObject.FindWithTag("Player").GetComponent<HealthSystem>();
            if (healthSystem == null) {
                Debug.LogWarning("HEALTH BAR: Can't find healthSystem of player");
            }
        }
        

        healthSystem.onDamaged += HealthSystem_onDamaged;
        healthSystem.onHealed += HealthSystem_onHealed;
        healthSystem.onDieCallback += HealthSystem_onDied;
        healthSystem.onHealthAmountMaxChanged += HealthSystem_onHealthAmountMaxChanged;

        UpdateBar();
    }

    private void HealthSystem_onHealthAmountMaxChanged(object sender, System.EventArgs e) {
        UpdateBar();
    }

    private void HealthSystem_onDied(GameObject enemy) {
        UpdateBar();
    }

    private void HealthSystem_onHealed(int healing, bool showPopup) {
        UpdateBar();
    }

    private void HealthSystem_onDamaged(int damage, Vector2 impactTransform, bool isCritical) {
        UpdateBar();
    }

    private void UpdateBar() {
        float targetScale = healthSystem.GetHealthAmountNormalized();

        if (lerpCoroutine != null) {
            StopCoroutine(lerpCoroutine);
        }
        lerpCoroutine = StartCoroutine(LerpFillBar(targetScale));

        //barFill.localScale = new Vector3(healthSystem.GetHealthAmountNormalized(), 1, 1);

        if (healthSystem.GetHealthAmountNormalized() <= 0.3f) {
            barFill.GetComponent<Image>().color = redColor;
        } else {
            barFill.GetComponent<Image>().color = greenColor;
        }

        hpAmount.text = $"{healthSystem.GetHealthAmount()}/{healthSystem.GetHealthAmountMax()}";
    }
    
    private IEnumerator LerpFillBar(float targetValue) {
        float startValue = barFill.localScale.x;
        float time = 0f;

        while (time < lerpDuration) {
            time += Time.deltaTime;
            float t = time / lerpDuration;

            float newValue = Mathf.Lerp(startValue, targetValue, t);

            barFill.localScale = new Vector3(newValue, 1, 1);

            yield return null;
        }
        barFill.localScale = new Vector3(targetValue, 1, 1);

        lerpCoroutine = null;
    }

    private void OnDisable() {
        healthSystem.onDamaged -= HealthSystem_onDamaged;
        healthSystem.onHealed -= HealthSystem_onHealed;
        healthSystem.onDieCallback -= HealthSystem_onDied;
        healthSystem.onHealthAmountMaxChanged -= HealthSystem_onHealthAmountMaxChanged;
    }
}
