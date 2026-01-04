using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour {

    private TextMeshPro textMesh;
    private float lifeTime = 0.7f;
    private float moveSpeed = 3f;
    private Color textColor;

    private bool isHealingPopup = false;

    private float timer;


    private void Awake() {
        textMesh = GetComponent<TextMeshPro>();
        
    }

    public void Setup(int damage, Color color, float size) {
        isHealingPopup = false;
        textMesh.text = damage.ToString();
        textMesh.color = color;
        textMesh.fontSize = size;
        textColor = color;
        timer = lifeTime;
        transform.position = new Vector2(transform.position.x + Random.Range(-0.1f, 0.1f),
                                            transform.position.y+ Random.Range(-0.1f, 0.1f));
    }

    public void SetupHeal(int heal, Color color, float size) {
        isHealingPopup = true;
        textMesh.text = "+" + heal.ToString();
        textMesh.color = color;
        textMesh.fontSize = size;
        textColor = color;
        timer = lifeTime;
        transform.position = new Vector2(transform.position.x + Random.Range(-0.1f, 0.1f),
                                            transform.position.y + Random.Range(-0.1f, 0.1f));
    }

    private void Update() {
        if (isHealingPopup) {
            // Healing popup
            transform.position += Vector3.up * moveSpeed * 0.3f * Time.deltaTime;
        }
        else {
            // Damage popup
            transform.position += Vector3.up * moveSpeed * Time.deltaTime;
        }
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                textColor.a = Mathf.Lerp(textColor.a, 0, Time.deltaTime * 5);
                textMesh.color = textColor;

                if (textColor.a <= 0.01f)
                {
                    //gameObject.SetActive(false);
                    DamagePopupManager.Instance.ReturnToPool(this.gameObject);
                }
            }

        
        
    }

}
