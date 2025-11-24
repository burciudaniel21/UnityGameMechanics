using UnityEngine;

public class DisableGameObjectOnTrigger : MonoBehaviour
{
    public GameObject[] objectsToDisable;

    private void OnTriggerEnter(Collider other)
    {
        foreach(GameObject gameObject in objectsToDisable)
        {
            gameObject.SetActive(false);
        }
    }
}
