using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class CameraShake : MonoBehaviour
{
    //How to Use

    //Add this script to your Camera.

    //From any other script, call:
    //e.g. Camera.main.GetComponent<CameraShake>().Shake(0.2f, 0.2f);
    //    This will shake the camera for 0.2 seconds with 0.2 strength.

    float duration = 0f;
    float strength = 0.1f;
    Vector3 originalPos;

    void Start()
    {
        originalPos = transform.localPosition;
    }

    void Update()
    {
        if (duration > 0f)
        {
            transform.localPosition = originalPos + Random.insideUnitSphere * strength;
            duration -= Time.deltaTime;

            if (duration <= 0f)
                transform.localPosition = originalPos;
        }
    }

    // Call this from other scripts
    public void Shake(float time, float power)
    {
        duration = time;
        strength = power;
    }
}
