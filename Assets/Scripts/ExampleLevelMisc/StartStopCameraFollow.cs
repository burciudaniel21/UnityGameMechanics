using UnityEngine;

public class StartStopCameraFollow : MonoBehaviour
{
    public SmoothFollowCamera followCamera;
    public bool follow;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (follow == true)
            {
                followCamera.transform.parent = null;

                followCamera.enabled = true;
            }
            else
            {
                followCamera.transform.parent = other.gameObject.transform;
                followCamera.transform.localPosition = new Vector3(0f, 3.5f, -15f);
                followCamera.enabled = false;
            }
        }
    }

}
