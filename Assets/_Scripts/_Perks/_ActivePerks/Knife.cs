using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Knife : MonoBehaviour {

    [SerializeField] private Transform visual;
    [SerializeField] private float rotationSpeed = 100f;
    [SerializeField] private float destroyAfterSec = 4;

    private Vector2 moveDirection;
    private float moveSpeed;
    private int penetrationLefts;
    private float pushbackDistance;
    private int damage;
    private float pushDuration = 0.15f;


    public void Initialize(Vector2 direction, int damage, float speed, int penetration, float pushDistance) {
        moveDirection = direction;
        this.damage = damage;
        moveSpeed = speed;
        penetrationLefts = penetration;
        pushbackDistance = pushDistance;
    }
    private void Start() {
        FunctionTimer.Create(DestroySelf, destroyAfterSec, name);
    }
    private void Update() {
        HandleKnifeSpinning();

        // TODO Add spinning to visual
    }

    private void HandleKnifeSpinning() {
        visual.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        // Hit something
        Debug.Log($"KNIFE:{this.name} knife hit something");
        IDamageable damagable = collision.GetComponentInParent<IDamageable>();

        if (damagable != null) {

            Debug.Log("KNIFE: knife hit IDamagable");
            damagable.TakeDamage(damage, collision.transform.position, false);
            penetrationLefts--;
            if (penetrationLefts <= 0) {
                DestroySelf();
            }
        }

        if (collision.TryGetComponent(out IKnockbackable iKnockbackable)) {

            Vector2 pushDir = (collision.transform.position - transform.position).normalized;
            iKnockbackable.Knockback(pushDir,pushbackDistance,pushDuration);
        }
    }

    private void DestroySelf() {
        FunctionTimer.StopTimer(name);
        Destroy(gameObject);
    }
}
