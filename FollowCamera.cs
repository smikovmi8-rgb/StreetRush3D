using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0,5.5f,-11f);
    void LateUpdate()
    {
        if (!target) return;
        transform.position = Vector3.Lerp(transform.position, target.position + offset, Time.deltaTime*5f);
        transform.LookAt(target.position + new Vector3(0,.65f,5f));
    }
}
