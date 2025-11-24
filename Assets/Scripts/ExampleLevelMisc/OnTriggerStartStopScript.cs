using UnityEngine;

public class OnTriggerStartStopScript : MonoBehaviour
{
    public Behaviour script;
    public bool enable = true;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            if (enable)
            {
                script.enabled = true;
            }
            else
            {
                script.enabled = false;
            }
        }
    }
}
