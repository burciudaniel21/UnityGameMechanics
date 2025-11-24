using Unity.VisualScripting;
using UnityEngine;

public class SmoothFollowCamera : MonoBehaviour
{

    //Add this script to your Camera.

    //Drag the player (or any object) into the target field.

    //Set an offset:
        //For a typical 3D game: x: 0, y: 5, z: -10
        //For 2D: x: 0, y: 0, z: -10

    //Adjust smoothSpeed until movement feels right.

    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            desired,
            smoothSpeed * Time.deltaTime
        );
    }
}
