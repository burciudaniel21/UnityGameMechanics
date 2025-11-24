using UnityEngine;

//This script makes a game object move between multiple patrol points.

//How to Use:
//1.Create empty GameObjects in the scene and position them as patrol points.
//2.Add this script to your NPC.
//3.Drag the empty GameObjects into the points[] array.
//4.Set speed.

public class PatrolPath : MonoBehaviour
{
    public Transform[] points;
    public float speed = 2f;
    int index = 0;

    void Update()
    {
        if (points.Length == 0) return;

        Transform target = points[index];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            index++;
            if (index >= points.Length)
            {
                index = 0;
            }
        }
    }
}
