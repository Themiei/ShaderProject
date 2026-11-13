using UnityEngine;
[ExecuteInEditMode]
public class LightObject : MonoBehaviour
{
    [SerializeField] Vector3 direction = new Vector3(0, -1, 0);
    [SerializeField] Color lightColor;
    [SerializeField] float smoothness;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        direction = transform.rotation * new Vector3(0, -1, 0);
        direction = direction.normalized;

        SendToShader();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 1);
        Gizmos.DrawRay(transform.position, direction * 10.0f);
    }

    private void SendToShader()
    {
        Shader.SetGlobalVector("_lightPosition", transform.position);
        Shader.SetGlobalVector("_lightDirection", direction);
        Shader.SetGlobalColor("_lightColor", lightColor);
        Shader.SetGlobalFloat("_smoothness", smoothness);
    }
}
