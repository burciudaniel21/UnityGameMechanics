using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
using static UnityEngine.Rendering.DebugUI.Table;

public class MeleeAttack : MonoBehaviour //This works together with the melee hitbox script
{
    public GameObject hitbox;
    public float activeTime = 0.2f;

    float timer = 0f;

    //How to Use
        //1. Player
        //Add MeleeAttack.cs
        //Create a child object - call it Hitbox
        //Add collider(trigger) to Hitbox
        //Add MeleeHitbox.cs to Hitbox
        //Drag Hitbox into the MeleeAttack “hitbox” slot

        //2. Enemy
        //Add collider + rigidbody (can be kinematic)

        //3. Attack
        //Press F - hitbox activates briefly → damages enemies.

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            hitbox.SetActive(true);
            timer = activeTime;
        }

        if (timer > 0f)
        {
            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                hitbox.SetActive(false);
            }
        }
    }
}
