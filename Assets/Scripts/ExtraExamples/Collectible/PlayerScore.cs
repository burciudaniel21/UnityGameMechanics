using UnityEngine;
public class PlayerScore : MonoBehaviour
{
    //How to Use
        //1. Player
        //Add PlayerScore to your player object.

        //2. Collectible Item
        //Create a small cube, sphere, coin, gem, etc.
        //Add a Collider, set Is Trigger.
        //Add Collectible script.
        //Set the value(e.g., 1, 5, 10).

        //3. Play
        //When the player touches the collectible, it adds score and disappears.

    public int score = 0;

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Score: " + score);
    }
}
