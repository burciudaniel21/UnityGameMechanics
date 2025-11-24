using UnityEngine;

public class Spawner : MonoBehaviour
{
    //How to Use

    //Create an empty GameObject → name it Spawner.
    //Add the Spawner script.
    //Drag a prefab into the prefab slot.
    //Set the interval (seconds between spawns).
    //Press Play → it spawns objects at the spawner’s position.

    public GameObject prefab;
    public float interval = 2f;

    float timer = 0f;

    void Update()
    {
        if (prefab == null)
        {
            return;
        }

        timer += Time.deltaTime;

        if (timer >= interval)
        {
            Instantiate(prefab, transform.position, transform.rotation);
            timer = 0f;
        }
    }
}
