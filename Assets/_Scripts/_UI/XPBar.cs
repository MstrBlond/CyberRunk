using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class XPBar : MonoBehaviour {

    [SerializeField] private UnityEngine.Transform barFill;
    [SerializeField] private TextMeshProUGUI level;
    [SerializeField] private TextMeshProUGUI xpAmount;

    private Coroutine lerpCoroutine;
    private float lerpDuration = 0.2f;

    private void OnEnable() {

        XPManager.Instance.onXPChanged += onXPChanged;
        
        onXPChanged(XPManager.Instance.GetCurrentXP(), XPManager.Instance.GetXPToNextLevel());
    }

    private void UpdateXPBar() {

        if (barFill == null) return;

        float targetScale = XPManager.Instance.GetXPNormalized();

        if (lerpCoroutine != null) {
            StopCoroutine(lerpCoroutine);
        }
        lerpCoroutine = StartCoroutine(LerpFillBar(targetScale));
        xpAmount.text = $"{XPManager.Instance.GetCurrentXP()}/{XPManager.Instance.GetXPToNextLevel()}";
    }

    private void UpdateLevel() {
        level.text = XPManager.Instance.GetCurrentLevel().ToString();
    }

    private void onXPChanged(int currentXP, int XPToNextLevel) {
        UpdateXPBar();
        UpdateLevel();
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
        if (XPManager.Instance != null) {
            XPManager.Instance.onXPChanged -= onXPChanged;
        }
    }
}

