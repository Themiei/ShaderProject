
using UnityEngine;
using UnityEngine.InputSystem;

public class OrbitCamera : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private Transform target;
    [SerializeField] private Vector3 targetOffset;
    [SerializeField] private float orbitSpeed = 0.2f;
    [SerializeField] private float zoomSpeed = 0.5f;
    [SerializeField] private float minZoom = 2f;
    [SerializeField] private float maxZoom = 20f;
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 60f;

    float yaw;
    float pitch;
    float distance;
    void Start()
    {
        if (target == null)
            return;
        Vector3 pivot = target.position + targetOffset;
        distance = (transform.position - pivot).magnitude;
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
        if(pitch > 180f)
        {
            pitch -= 360f;
        }
    }

    void LateUpdate()
    {
        if (target == null)
            return;
        
        Mouse mouse = Mouse.current;
        if(mouse == null)
            return;

        if (mouse.rightButton.IsPressed())
        {
            Vector2 delta = mouse.delta.ReadValue();
            yaw += delta.x * orbitSpeed;
            pitch -= delta.y * orbitSpeed;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        float scroll = mouse.scroll.ReadValue().y;

        if(scroll != 0)
        {
            distance -= Mathf.Sign(scroll) * zoomSpeed;
            distance = Mathf.Clamp(distance, minZoom, maxZoom);
        }
        Vector3 pivot = target.position + targetOffset;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        transform.position = pivot - rotation * Vector3.forward * distance;
        transform.rotation = rotation;
    }
    
}
