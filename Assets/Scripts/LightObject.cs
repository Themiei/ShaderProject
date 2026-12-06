
using UnityEngine;
using System.Collections.Generic;
[ExecuteInEditMode]
public class LightObject : MonoBehaviour
{
    
    


    [SerializeField] Vector3 direction = new Vector3(0, -1, 0);
    [SerializeField] Color lightColor;
    [SerializeField] float smoothness;
    [SerializeField] LightType type;
    [SerializeField][UnityEngine.Range(0f, 10f)] private float intensity;
    [SerializeField] private Vector3 attenuation = new Vector3(1f, 0.09f, 0.032f);
    [SerializeField] private float spotLightCutOff;
    [SerializeField] private float spotLightInnerCutOff;
    [SerializeField] private string materialFolder;
    [SerializeField]
    [UnityEngine.Range(0.01f, 100f)]
    private float lightRange = 5.0f;
    public static readonly List<LightObject> All = new();
    public Vector3 Direction => (transform.rotation * Vector3.down).normalized;
    public Vector4 FinalColor => lightColor.linear * intensity;
    public LightType Type => type;
    public float LightRange => lightRange;
    public Vector3 Attenuation => attenuation;
    public float SpotLightCutOff => spotLightCutOff;
    public float SpotLightInnerCutOff => spotLightInnerCutOff;
    public int ShadowSlot
    {
        get
        {
            var smr = GetComponent<ShadowMapRenderer>();
            if (!smr)
                return 0;
            if (!smr.isActiveAndEnabled)
                return 0;
            return smr.ShadowSlot + 1;
        }
    }
    public enum LightType
    {
        DIRECTIONAL = 0,
        POINT = 1,
        SPOT = 2
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnEnable() 
    { 
        if (!All.Contains(this)) 
            All.Add(this); 
    }
    void OnDisable() 
    { 
        All.Remove(this); 
    }

    // Update is called once per frame
    void Update()
    {
        direction = transform.rotation * new Vector3(0, -1, 0);
        direction = direction.normalized;

    }

    private void OnDrawGizmos()
    {
        Vector3 position = transform.position;
        Vector3 lightDirection = (transform.rotation * Vector3.down).normalized;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(position, 1);

        switch (type)
        {
            case LightType.DIRECTIONAL:
                Gizmos.DrawRay(position, lightDirection * 5.0f);
                break;
            case LightType.POINT:
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(position, lightRange);
                break;
            case LightType.SPOT:
                DrawSpotCone(position, lightDirection, lightRange, spotLightCutOff, Color.yellow);
                break;


        }
    }

    private void DrawSpotCone(Vector3 position, Vector3 direction, float range, float cutOffAngle, Color color)
    {
        Gizmos.color = color;
        direction.Normalize();

        float radius = Mathf.Tan(cutOffAngle * Mathf.Deg2Rad) * range;
        Vector3 endPosition = position + direction * range;
        Vector3 right = Vector3.Cross(direction, Vector3.up);

        if (right.sqrMagnitude < 0.001f)
        {
            right = Vector3.Cross(direction, Vector3.forward);
        }

        right.Normalize();

        Vector3 up = Vector3.Cross(right, direction).normalized;

        int segments = 32;

        for(int i = 0; i < segments; i++)
        {
            float angle1 = i * Mathf.PI * 2.0f / segments;
            float angle2 = (i + 1) * Mathf.PI * 2.0f / segments;

            Vector3 point1 = endPosition + (right * Mathf.Cos(angle1) * Mathf.Sin(angle1)) * radius;
            Vector3 point2 = endPosition + (right * Mathf.Cos(angle2) * Mathf.Sin(angle2)) * radius;

            Gizmos.DrawLine(point1, point2);

            if(i % 8 == 0)
            {
                Gizmos.DrawLine(position, point1);
            }
        }
    }

    private void OnValidate()
    {
        spotLightCutOff = Mathf.Max(spotLightCutOff, spotLightInnerCutOff);
    }

    
}
