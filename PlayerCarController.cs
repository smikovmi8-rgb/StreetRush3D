using UnityEngine;

public class PlayerCarController : MonoBehaviour
{
    public float forwardSpeed = 17f;
    public float laneWidth = 3.3f;
    public float steerSmooth = 10f;
    int lane = 0;
    float targetX;

    void Update()
    {
        // Keyboard controls are useful in the Unity Editor; on phones use the on-screen arrows.
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) Steer(-1);
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) Steer(1);
        transform.position += Vector3.forward * forwardSpeed * Time.deltaTime;
        targetX = lane * laneWidth;
        var p = transform.position;
        p.x = Mathf.Lerp(p.x, targetX, Time.deltaTime * steerSmooth);
        transform.position = p;
    }

    public void Steer(int direction) { lane = Mathf.Clamp(lane + direction, -1, 1); }
}
