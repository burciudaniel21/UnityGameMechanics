using UnityEngine;

public class MeleeHitbox : MonoBehaviour
{
    public int damage = 1;

    void OnTriggerEnter(Collider other)
    {
        if (other != null)
        {
            Debug.Log($"Melee attack hit {other.gameObject.name}");
        }
    }
}
