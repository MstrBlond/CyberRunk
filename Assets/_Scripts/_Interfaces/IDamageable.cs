using UnityEngine;

public interface IDamageable {
    public void TakeDamage(int damage, Vector2 impactPoint, bool isCritical);
}
