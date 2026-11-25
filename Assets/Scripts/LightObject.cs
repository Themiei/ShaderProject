using UnityEditor;
using UnityEngine;
using System.Collections.Generic;


using System.IO;
using NUnit.Framework;
[ExecuteInEditMode]
public class LightObject : MonoBehaviour
{
    [ContextMenu("Format Materials", false)]
    void FormatMaterials()
    {
        var assets = AssetDatabase.FindAssetGUIDs("", new string[] { materialFolder });

        mat.Clear();

        foreach(GUID guid in assets)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (Directory.Exists(path))
                continue;

            Material obj = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (!obj)
                continue;

            mat.Add(obj);
        }
    }
    


    [SerializeField] Vector3 direction = new Vector3(0, -1, 0);
    [SerializeField] Color lightColor;
    [SerializeField] float smoothness;
    [SerializeField] Type type;
    [SerializeField][UnityEngine.Range(0f, 10f)] private float intensity;
    [SerializeField] private Vector3 attenuation = new Vector3(1f, 0.09f, 0.032f);
    [SerializeField] private float spotLightCutOff;
    [SerializeField] private float spotLightInnerCutOff;
    [SerializeField] private string materialFolder;
    [SerializeField]
    [UnityEngine.Range(0.01f, 100f)]
    private float lightRange = 5.0f;

    [SerializeField]
    private List<Material> mat = new();
    public enum Type
    {
        DIRECTIONAL = 0,
        POINT = 1,
        SPOT = 2
    }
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
        Vector3 position = transform.position;
        Vector3 lightDirection = (transform.rotation * Vector3.down).normalized;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(position, 1);

        switch (type)
        {
            case Type.DIRECTIONAL:
                Gizmos.DrawRay(position, lightDirection * 5.0f);
                break;
            case Type.POINT:
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(position, lightRange);
                break;
            case Type.SPOT:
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

    private void SendToShader()
    {
        foreach(Material m in mat)
        {
            m.SetVector("_lightPosition", transform.position);
            m.SetVector("_lightDirection", direction);
            m.SetColor("_lightColor", lightColor);
            m.SetFloat("_smoothness", smoothness);
            m.SetInteger("_lightType", (int)type);
            m.SetFloat("_lightIntensity", intensity);
            m.SetVector("_attenuation", attenuation);
            m.SetFloat("_spotLightCutOff", spotLightCutOff);
            m.SetFloat("_spotLightInnerCutOff", spotLightInnerCutOff);
            m.SetFloat("_lightRange", lightRange);
        }
      
    }
}
