using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class FollowTarget : MonoBehaviour
{
    //How to Use:

    //Add this script to any NPC or object.
    //Drag the object you want to follow into the target field.
    //Set speed.

    public Transform target;
    public float speed = 2f;

    void Update()
    {
        if (target == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );
    }
}
