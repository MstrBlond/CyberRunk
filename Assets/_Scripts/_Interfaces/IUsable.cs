using UnityEngine;

public interface IUsable {
    public void UseItem();
    public void TickUpdate();
    public void Initialize(GameObject player);
}
