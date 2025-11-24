using UnityEngine;

public class CameraShakeTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Camera.main.GetComponent<CameraShake>().Shake(0.2f, 0.2f); //Example of how to use camera shake
    }
}
