using NUnit.Framework;
using UnityEngine;

public class EnableObjectsOnTrigger : MonoBehaviour
{
    public GameObject[] gameObjectsToEnable;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            foreach(GameObject gameObject in gameObjectsToEnable)
            {
                gameObject.SetActive(true);
            }
        }
    }
}
