using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int value = 1;

    void OnTriggerEnter(Collider other)
    {
        PlayerScore score = other.GetComponent<PlayerScore>();
        if (score != null)
        {
            score.AddScore(value);
            Destroy(gameObject);
        }
    }
}
