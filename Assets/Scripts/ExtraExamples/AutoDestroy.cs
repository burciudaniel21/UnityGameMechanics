using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public float timer = 2f;
    void Update()
    {
        Destroy(gameObject, timer);
    }
}
